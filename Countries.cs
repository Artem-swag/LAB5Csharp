using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_05_C__
{
    internal class Countries
    {
        private int _countryId;
        private string? _contryName;

        public int CountryId
        {
            get { return _countryId; }
            set { _countryId = value; }
        }

        public string? CountryName
        {
            get { return _contryName; }
            set { _contryName = value; }
        }
        public override string ToString()
        {
            return $"{CountryId} | {CountryName}";
        }
    }
}
