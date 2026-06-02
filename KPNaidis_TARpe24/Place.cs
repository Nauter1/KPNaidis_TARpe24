using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace KPNaidis_TARpe24
{
    public class Place
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ImagePath { get; set; }

        public string Category { get; set; }

        public bool IsFavorite { get; set; }
    }
}
