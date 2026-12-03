using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;   
using NPOI.SS.UserModel;     
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Text;

namespace Lab_05_C__
{
    internal class Football
    {
        private readonly string _path;
        private List<Countries> _countries = new();
        private List<Clubs> _clubs = new();
        private List<Achievements> _achievements = new();

        public Football(string path)
        {
            _path = path;

            _countries = new List<Countries>();
            _clubs = new List<Clubs>();
            _achievements = new List<Achievements>();
        }

        public List<Countries> Countries
        {
            get { return _countries; }
        }

        public List<Clubs> Clubs
        {
            get { return _clubs; }
        }

        public List<Achievements> Achievements
        {
            get { return _achievements; }
        }

        public void Load()
        {
            using (var fs = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IWorkbook workbook = new HSSFWorkbook(fs);

                ISheet sheetCountries = workbook.GetSheet("Страны");
                if (sheetCountries != null)
                {
                    for (int i = 1; i <= sheetCountries.LastRowNum; i++)
                    {
                        IRow row = sheetCountries.GetRow(i);
                        if (row == null) continue;

                        var country = new Countries();
                        country.CountryId = (int)row.GetCell(0).NumericCellValue;
                        country.CountryName = row.GetCell(1)?.ToString() ?? "";

                        _countries.Add(country);
                    }
                }

                ISheet sheetClubs = workbook.GetSheet("Клубы");
                if (sheetClubs != null)
                {
                    for (int i = 1; i <= sheetClubs.LastRowNum; i++)
                    {
                        IRow row = sheetClubs.GetRow(i);
                        if (row == null) continue;

                        var club = new Clubs();
                        club.ClubId = (int)row.GetCell(0).NumericCellValue;
                        club.ClubName = row.GetCell(1)?.ToString() ?? "";
                        club.CountryId = (int)row.GetCell(2).NumericCellValue;

                        _clubs.Add(club);
                    }
                }

                ISheet sheetAchievements = workbook.GetSheet("Достижения");
                if (sheetAchievements != null)
                {
                    for (int i = 1; i <= sheetAchievements.LastRowNum; i++)
                    {
                        IRow row = sheetAchievements.GetRow(i);
                        if (row == null) continue;

                        var ach = new Achievements();
                        ach.ClubId = (int)row.GetCell(0).NumericCellValue;
                        ach.Gold = (int)row.GetCell(1).NumericCellValue;
                        ach.Silver = (int)row.GetCell(2).NumericCellValue;
                        ach.Bronze = (int)row.GetCell(3).NumericCellValue;
                        ach.Cup = (int)row.GetCell(4).NumericCellValue;
                        ach.FailedCup = (int)row.GetCell(5).NumericCellValue;
                        ach.ChampionLeague = (int)row.GetCell(6).NumericCellValue;
                        ach.FailedChampionLeague = (int)row.GetCell(7).NumericCellValue;
                        ach.EuropeLeague = (int)row.GetCell(8).NumericCellValue;
                        ach.FailedEuropeLeague = (int)row.GetCell(9).NumericCellValue;
                        ach.CupOfCups = (int)row.GetCell(10).NumericCellValue;
                        ach.FailedCupOfCups = (int)row.GetCell(11).NumericCellValue;
                        ach.ConferenceLeague = (int)row.GetCell(12).NumericCellValue;
                        ach.FailedConferenceLeague = (int)row.GetCell(13).NumericCellValue;

                        _achievements.Add(ach);
                    }
                }

            }
        }
        public void PrintAll()
        {
            Console.WriteLine("Страны");
            foreach (var c in _countries)
            {
                Console.WriteLine(c);
            }
            Console.WriteLine();
            Console.WriteLine("Клубы");
            foreach (var c1 in _clubs)
            {
                Console.WriteLine(c1);
            }
            Console.WriteLine();
            Console.WriteLine("Достижения");
            foreach (var a in _achievements)
            {
                Console.WriteLine(a);
            }
        }
        public bool DeleteCountry(int id)
        {
            var clubIds = _clubs
                .Where(c => c.CountryId == id)
                .Select(c => c.ClubId)
                .ToList();

            foreach (var clubId in clubIds)
                DeleteClub(clubId);

            return _countries.RemoveAll(c => c.CountryId == id) > 0;
        }
        public bool DeleteClub(int id)
        {
            _achievements.RemoveAll(a => a.ClubId == id);

            return _clubs.RemoveAll(c => c.ClubId == id) > 0;
        }
        public bool AddCountry(Countries c)
        {
            if (_countries.Any(x => x.CountryName == c.CountryName))
                return false;   

            c.CountryId = _countries.Any() ? _countries.Max(x => x.CountryId) + 1 : 1;
            _countries.Add(c);
            return true;
        }
        public bool AddClub(Clubs cl)
        {
            if (_clubs.Any(x => x.ClubName == cl.ClubName))
                return false;   

            cl.ClubId = _clubs.Any() ? _clubs.Max(x => x.ClubId) + 1 : 1;
            _clubs.Add(cl);
            return true;
        }
        public bool AddAchievement(Achievements a)
        {
            if (_achievements.Any(x => x.ClubId == a.ClubId))
                return false;

            _achievements.Add(a);
            return true;
        }
        public List<Clubs> ClubsInIdRange(int from, int to)
        {
            return _clubs
                .Where(c => c.ClubId >= from && c.ClubId <= to)
                .OrderBy(c => c.ClubId)
                .ToList();
        }
        public int TotalClubs()
        {
            return _clubs.Count;
        }
        public List<(string Club, string Country)> ClubsWithCountry()
        {
            return (from cl in _clubs
                    join co in _countries on cl.CountryId equals co.CountryId
                    select (cl.ClubName, co.CountryName)).ToList();
        }
        public List<(string Club, string Country, int Gold)> ClubsWithGold()
        {
            return (from cl in _clubs
                    join co in _countries on cl.CountryId equals co.CountryId
                    join a in _achievements on cl.ClubId equals a.ClubId
                    select (cl.ClubName, co.CountryName, a.Gold)).ToList();
        }
        public int GoldByCountry(string countryName)
        {
            return (from cl in _clubs
                    join co in _countries on cl.CountryId equals co.CountryId
                    join a in _achievements on cl.ClubId equals a.ClubId
                    where co.CountryName == countryName
                    select a.Gold).Sum();
        }

        public void SaveTable()
        {
            IWorkbook workbook = new HSSFWorkbook();
            ISheet sheetC = workbook.CreateSheet("Страны");

            IRow headerC = sheetC.CreateRow(0);
            headerC.CreateCell(0).SetCellValue("ID страны");
            headerC.CreateCell(1).SetCellValue("Название");

            for (int i = 0; i < _countries.Count; i++)
            {
                IRow row = sheetC.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(_countries[i].CountryId);
                row.CreateCell(1).SetCellValue(_countries[i].CountryName ?? "");
            }

            ISheet sheetCl = workbook.CreateSheet("Клубы");
            IRow headerCl = sheetCl.CreateRow(0);
            headerCl.CreateCell(0).SetCellValue("ID клуба");
            headerCl.CreateCell(1).SetCellValue("Название");
            headerCl.CreateCell(2).SetCellValue("ID страны");

            for (int i = 0; i < _clubs.Count; i++)
            {
                IRow row = sheetCl.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(_clubs[i].ClubId);
                row.CreateCell(1).SetCellValue(_clubs[i].ClubName ?? "");
                row.CreateCell(2).SetCellValue(_clubs[i].CountryId);

            }

            ISheet sheetA = workbook.CreateSheet("Достижения");

            IRow headerA = sheetA.CreateRow(0);
            headerA.CreateCell(0).SetCellValue("ID клуба");
            headerA.CreateCell(1).SetCellValue("Золото");
            headerA.CreateCell(2).SetCellValue("Серебро");
            headerA.CreateCell(3).SetCellValue("Бронза");
            headerA.CreateCell(4).SetCellValue("К");
            headerA.CreateCell(5).SetCellValue("ФК");
            headerA.CreateCell(6).SetCellValue("ЛЧ");
            headerA.CreateCell(7).SetCellValue("ФЛЧ");
            headerA.CreateCell(8).SetCellValue("ЛЕ");
            headerA.CreateCell(9).SetCellValue("ФЛЕ");
            headerA.CreateCell(10).SetCellValue("КОК");
            headerA.CreateCell(11).SetCellValue("ФКОК");
            headerA.CreateCell(12).SetCellValue("ЛК");
            headerA.CreateCell(13).SetCellValue("ФЛК");

            for (int i = 0; i < _achievements.Count; i++)
            {
                IRow row = sheetA.CreateRow(i + 1);
                var a = _achievements[i];

                row.CreateCell(0).SetCellValue(a.ClubId);
                row.CreateCell(1).SetCellValue(a.Gold);
                row.CreateCell(2).SetCellValue(a.Silver);
                row.CreateCell(3).SetCellValue(a.Bronze);
                row.CreateCell(4).SetCellValue(a.Cup);
                row.CreateCell(5).SetCellValue(a.FailedCup);
                row.CreateCell(6).SetCellValue(a.ChampionLeague);
                row.CreateCell(7).SetCellValue(a.FailedChampionLeague);
                row.CreateCell(8).SetCellValue(a.EuropeLeague);
                row.CreateCell(9).SetCellValue(a.FailedEuropeLeague);
                row.CreateCell(10).SetCellValue(a.CupOfCups);
                row.CreateCell(11).SetCellValue(a.FailedCupOfCups);
                row.CreateCell(12).SetCellValue(a.ConferenceLeague);
                row.CreateCell(13).SetCellValue(a.FailedConferenceLeague);
            }
            using (var fs = new FileStream(_path, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }
    }
}
