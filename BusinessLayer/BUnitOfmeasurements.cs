using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BUnitOfmeasurements
    {
        private DUnitOfMeasurements objtUnitOfMeasurements = new DUnitOfMeasurements();

        public List<EUnitOfMeasurement> ListUnitOfMeasurements()
        {
            return objtUnitOfMeasurements.ListUnitOfMeasurement();
        }
        public int Create(EUnitOfMeasurement unitOfMeasurement, out string Message)
        {
            return objtUnitOfMeasurements.Create(unitOfMeasurement, out Message);
        }
        public bool Edit(EUnitOfMeasurement unitOfMeasurement, out string Message)
        {
            return objtUnitOfMeasurements.Edit(unitOfMeasurement, out Message);
        }
        public bool Delete(EUnitOfMeasurement unitOfMeasurement, out string Message)
        {
            return objtUnitOfMeasurements.Delete(unitOfMeasurement, out Message);
        }
    }
}
