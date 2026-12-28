using Assets.Scripts.Configs.Abstract;
using Assets.Scripts.Configs;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Services;
using Assets.Scripts.Utils;
using System.Collections.Generic;
using System.Linq;


namespace Assets.Scripts.Constructor
{
    public class BigBassBaseConstructor : BigBassAbstractConstructor
    {
        public new BigBassSlotModule module;
		protected new BaseAbstractConfig config => base.config as BaseAbstractConfig;
        protected int fieldWidth;
        protected int fieldHeight;

        public BigBassBaseConstructor(BaseAbstractConfig config, IRandom random) : base(config, random) { }

        protected override void Construct()
		{
			base.Construct();

			module = new BigBassSlotModule(config.Name, config.Description);
			module.Weight = 1;
            fieldWidth = config.FieldWidth;
            fieldHeight = config.FieldHeight;

			InitSymbols();
			InitCombinations();
			InitElesets();
			InitGameField();
			InitLines();
			InitReels();
            InitOverlayService();
            InitFishSymbolFactory();
		}

        protected virtual void InitSymbols()
        {
            module.symbols = new Symbols(config.Symbols);
        }

        protected virtual void InitCombinations()
        {
            module.combinations = new Combinations();
            foreach (var combination in config.Combinations)
            {
                AddCombination(combination.Key, combination.Value);
            }

            module.combinations.Prepare();
        }

        protected virtual void AddCombination(string name, double multiplier)
        {
			const string anticipationPrefix = "Anticipation";
			bool isAnticipation = name.StartsWith(anticipationPrefix);
			string combinationId = isAnticipation ? name.Substring(anticipationPrefix.Length) : name;
			string[] parts = combinationId.Split('x');
            Symbol symbol = module.symbols.Get(parts[0]);
            int quantity = int.Parse(parts[1]);
			Combination combo;
			if (isAnticipation)
			{
				combo = new AnticipationReelCountCombination(name, symbol, quantity, multiplier);
			}
			else if (parts[0] == "O")
			{
				combo = new ScatterCombination(name, symbol, quantity);
			}
			else
			{
				combo = new Combination(name, symbol, quantity, module.symbols.Get("W"), multiplier);
			}
            combo.SetBetPerLineMultiplier(config.LineGeometry.Length);
            module.combinations.Add(combo);
        }

        protected virtual void InitElesets()
        {
            module.elesets = new Elesets();

            var generator = module.elesets.Generate(module.symbols.collection.Values.ToArray(), fieldWidth);
            while (generator.MoveNext())
            {
                var currentBuffer = generator.Current;

                var trigger = module.combinations.GetTriggeredCombination(currentBuffer);

                if (trigger != null)
                {
                    var validEleset = new Eleset(currentBuffer.ToArray());
                    validEleset.Combination = trigger;

					validEleset.WildlessCombination = module.combinations.GetTriggeredWildlessCombination(currentBuffer);

                    trigger.AddEleset(validEleset);
                    module.elesets.Add(validEleset);
                }
            }

            var reelCountsGenerator = module.elesets.GenerateReelCounts(fieldWidth, fieldHeight);
			Symbol[] reelCountSymbols = module.combinations.countCombinationsCollection
				.Select(combination => combination.Symbol)
				.Concat(module.combinations.ScatterCollection.Select(combination => combination.Symbol))
				.Distinct()
				.ToArray();
            while (reelCountsGenerator.MoveNext())
            {
                var currentCounts = reelCountsGenerator.Current;
				foreach (Symbol symbol in reelCountSymbols)
                {
					var validEleset = new ReelCountEleset(symbol, currentCounts);
					ReelCountCombination[] triggers = module.combinations
						.GetTriggeredReelCountCombinations(validEleset)
						.ToArray();
					ScatterCombination scatterTrigger = symbol.IsScatter
						? module.combinations.GetScatterTriggeredCombination(validEleset.TotalCount)
						: null;
					if (triggers.Length == 0 && scatterTrigger == null) continue;

					scatterTrigger?.AddEleset(validEleset);

					foreach (var trigger in triggers)
					{
						trigger.AddEleset(validEleset);
					}

					module.elesets.Add(validEleset);
                }
            }

        }

        protected virtual void InitReels()
        {
            module.reels = new Reels(new Reel[fieldWidth], random);
            module.reels.ShuffleSequences = config.ShuffleReelSequences;
			DecodedReelConfig[] decodedReels = ReelConfigDecoder.Decode(config);
			if (decodedReels.Length != fieldWidth)
			{
				throw new System.Exception($"ReelsConfig length {decodedReels.Length} must be equal to field width {fieldWidth}.");
			}
            ValidateReelAllowedSymbolsConfig();

			for (int i = 0; i < fieldWidth; i++)
            {
                Reel reel = new Reel(i, random);
                ApplyReelAllowedSymbols(reel, i);

                Dictionary<Symbol, int> config = new Dictionary<Symbol, int>();
                foreach (var item in decodedReels[i].Symbols)
                {
                    config.Add(module.symbols.Get(item.Key), item.Value);
                }
                reel.SetConfig(config);

				Dictionary<Symbol, int[]> reelGroupsConfig = new Dictionary<Symbol, int[]>();
				foreach (var item in decodedReels[i].Groups)
                {
					reelGroupsConfig.Add(module.symbols.Get(item.Key), item.Value);
				}

                reel.SetReelGroupsConfig(reelGroupsConfig);

				List<Cell> cells = new List<Cell>();
                foreach (var cell in module.gameField.cells)
                {
                    if (cell.x == i)
                    {
                        cells.Add(cell);
                    }
                }
                reel.SetCells(cells);

                module.reels.collection[i] = reel;
            }
        }

        private void ApplyReelAllowedSymbols(Reel reel, int reelIndex)
        {
            if (config.ReelAllowedSymbols == null) return;
            if (!config.ReelAllowedSymbols.TryGetValue(reelIndex, out string[] allowedSymbols)) return;

            reel.allowedSymbols = new List<Symbol>();
            foreach (string symbolId in allowedSymbols)
            {
                Symbol symbol = module.symbols.Get(symbolId);
                if (symbol == null)
                {
                    throw new System.Exception($"Allowed symbol '{symbolId}' is not defined in base config symbols.");
                }

                reel.allowedSymbols.Add(symbol);
            }
        }

        private void ValidateReelAllowedSymbolsConfig()
        {
            if (config.ReelAllowedSymbols == null) return;

            foreach (int reelIndex in config.ReelAllowedSymbols.Keys)
            {
                if (reelIndex < 0 || reelIndex >= fieldWidth)
                {
                    throw new System.Exception($"Allowed symbols config has invalid reel index {reelIndex}.");
                }
            }
        }

        protected virtual void InitGameField()
        {
            Cell[] cells = new Cell[fieldWidth * fieldHeight];
            for (int y = 0; y < fieldHeight; y++)
            {
                for (int x = 0; x < fieldWidth; x++)
                {
                    int id = y * fieldWidth + x;
                    Cell cell = new Cell(id, x, y);
                    cells[id] = cell;
                }
            }
            module.gameField = new GameField(cells, fieldWidth, fieldHeight, random);
        }

        protected virtual void InitLines()
        {
            ScatterLine scatterLine = new ScatterLine("0", module.gameField.cells, module.symbols.Get("W"));
            Line[] lines = new Line[config.LineGeometry.Length];
            for (int i = 0; i < config.LineGeometry.Length; i++)
            {
                Cell[] cells = new Cell[config.LineGeometry[i].Length];
                for (int x = 0; x < config.LineGeometry[i].Length; x++)
                {
                    cells[x] = module.gameField.GetCell(config.LineGeometry[i][x]);
                }
                Line line = new Line((i + 1).ToString(), cells);

                lines[i] = line;
            }

            module.lines = new Lines(lines, scatterLine);
        }

        protected virtual void InitOverlayService()
        {
            module.overlayService = new OverlayService(module.gameField, module.symbols.GetScatter(), random);
            module.overlayService.SetScatterCountWeights(config.ScatterCountWeights);
        }

        protected virtual void InitFishSymbolFactory()
        {
            module.fishSymbolFactory = new FishSymbolFactory(
                (FishSymbol)module.symbols.Get("E"), config.FishPrizeWeights, random);
        }

    }
}
