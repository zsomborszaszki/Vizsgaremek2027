using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Infrastructure.Security
{
    public class DataSalt
    {
        private static byte[] RandomDataSalt = {
            0x7A, 0x13, 0xC4, 0x9F,
            0x02, 0xE8, 0x56, 0xB1,
            0x3D, 0xA0, 0x6C, 0xF7,
            0x88, 0x24, 0xDB, 0x41
        };

        public static byte[] GetRandomDataSalt
        {
            get { return RandomDataSalt; }
        }
    }
}
