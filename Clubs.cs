using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_05_C__
{
    internal class Clubs
    {
        private int _clubId;
        private string? _clubName;
        private int _countryId;

        public int CountryId
        {
            get { return _countryId; }
            set { _countryId = value; }
        }
        public int ClubId
        {
            get { return _clubId; }
            set { _clubId = value; }
        }
        public string? ClubName
        {
            get { return _clubName; }
            set { _clubName = value; }
        }

        public override string ToString()
        {
            return $"{ClubId} | {ClubName} | Номер страны:{CountryId}";
        }
    }
}
