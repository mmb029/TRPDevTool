using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPIntegriCheck
{
    public interface IRawDataProvider
    {
        /// <param name="length">一次要讀取的整數筆數。</param>
        /// <returns>長度為 <paramref name="length"/> 的 int[]，或空陣列 (失敗)。</returns>
        int[] GetRawData(int length);
    }
}
