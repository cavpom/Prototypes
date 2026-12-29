using Assets.Scripts.Configs.Abstract;
using Assets.Scripts.Configs;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Services;
using Assets.Scripts.Utils;
using System.Collections.Generic;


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
			InitGameField();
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
            string[] parts = name.Split('x');
            Symbol symbol = module.symbols.Get(parts[0]);
            int quantity = int.Parse(parts[1]);
            module.combinations.Add(new Combination(name, symbol, quantity, module.symbols.Get("W"), multiplier));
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

        protected virtual void InitOverlayService()
        {
            module.overlayService = new OverlayService(module.gameField, (MarkerSymbol)module.symbols.Get(MarkerSymbol.SymbolId), random);
            module.overlayService.SetMarkerMaskWeights(config.MarkerMaskWeights);
            module.mysteryTriggerService = new MysteryTriggerService(config.TriggerProbabilityByMask, random);
        }

        protected virtual void InitFishSymbolFactory()
        {
            module.fishSymbolFactory = new FishSymbolFactory(
                (FishSymbol)module.symbols.Get("E"), config.FishPrizeWeights, random);
        }

    }
}
