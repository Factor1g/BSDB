using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;    

namespace BusinessLogic
{
    public interface ISubcontractorServiceInterface
    {
        public List<AlvallalkozoWrapper> GetAll();
        public List<AlvallalkozoWrapper> SearchByName(string filter);
    }
}
