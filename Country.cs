using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_05_C__
{
    internal class Country
    {
        private int _countryId;
        private string? _countryName;

        public int CountryId
        {
            get { return _countryId; }
            set { _countryId = value; }
        }

        public string? CountryName
        {
            get { return _countryName; }
            set { _countryName = value; }
        }
        public override string ToString()
        {
            return $"{CountryId} | {CountryName}";
        }
    }
}
