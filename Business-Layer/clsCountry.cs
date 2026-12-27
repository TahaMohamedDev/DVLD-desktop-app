using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsCountry
    {
        public int CountryID { get; private set; }
        public string CountryName { get; private set; }

        private clsCountry(int CountryID , string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";
            if(CountryData.GetCountryByID(CountryID , ref CountryName))
            {
                return new clsCountry(CountryID, CountryName);
            }
            return null;
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;
            if(CountryData.GetCountryByName(CountryName , ref CountryID))
            {
                return new clsCountry(CountryID, CountryName);
            }
            return null;
        }

        public static DataTable GetAllCountries()
        {
            return CountryData.GetAllCountries();
        }

    }
}
