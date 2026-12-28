using Assets.Scripts.Utils;
using System.Collections.Generic;

namespace Assets.Scripts.Model.Base
{
    public class Elesets
    {
        public Dictionary<int, Eleset> Collection = new Dictionary<int, Eleset>();
		public Dictionary<int, ReelCountEleset> ReelCountCollection = new Dictionary<int, ReelCountEleset>();

		public IEnumerator<Eleset> GetEnumerator()
        {
            foreach (var eleset in Collection)
            {
                yield return eleset.Value;
            }
			foreach (var eleset in ReelCountCollection)
			{
				yield return eleset.Value;
			}
		}

        public void Add(Eleset eleset)
        {
            if (!Collection.ContainsKey(eleset.Hash))
            {
                Collection[eleset.Hash] = eleset;
            }
            else
            {
                Logger.Error($"Cannot add eleset with exists key {eleset.Hash}");
            }
        }

		public void Add(ReelCountEleset eleset)
		{
			if (!ReelCountCollection.ContainsKey(eleset.Hash))
			{
				ReelCountCollection[eleset.Hash] = eleset;
			}
			else
			{
				Logger.Error($"Cannot add reelCountEleset with exists key {eleset.Hash}");
			}
		}

		public IEnumerator<Symbol[]> Generate(Symbol[] symbols, int count)
        {
            Symbol[] buffer = new Symbol[count];
            int[] indices = new int[count];

            // �������������� ��������� ���������
            for (int i = 0; i < count; i++)
            {
                buffer[i] = symbols[0];
                indices[i] = 0;
            }

            while (true)
            {
                yield return buffer; // ������ ����� �� �������� �����������

                // ��������� � ��������� ������� (��� � ��������)
                int pos = 0;
                while (pos < count)
                {
                    indices[pos]++;
                    if (indices[pos] < symbols.Length)
                    {
                        buffer[pos] = symbols[indices[pos]];
                        break;
                    }

                    // ������� �������: ���������� �������, ���� � ����������
                    indices[pos] = 0;
                    buffer[pos] = symbols[0];
                    pos++;
                }

                // ���� ����� �� ������� ���������� �������� � �� ��������
                if (pos == count) break;
            }
        }

		public IEnumerator<int[]> GenerateReelCounts(int reelsCount, int maxCountPerReel)
		{
			int[] buffer = new int[reelsCount];

			while (true)
			{
				yield return buffer;

				int pos = 0;
				while (pos < reelsCount)
				{
					buffer[pos]++;
					if (buffer[pos] <= maxCountPerReel)
					{
						break;
					}

					buffer[pos] = 0;
					pos++;
				}

				if (pos == reelsCount) break;
			}
		}
    }
}
