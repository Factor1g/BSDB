using DataAccess;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class SubcontractorService : ISubcontractorServiceInterface
    {
        private readonly IBaseRepository<Alvallalkozok> _repository;
        private List<AlvallalkozoWrapper> _subcontractors;
        
        public SubcontractorService(IBaseRepository<Alvallalkozok> reporitory) 
        {
            _repository = reporitory;
        }

        public List<AlvallalkozoWrapper> GetAll()
        {
            _subcontractors = _repository.GetAll().Select(a => new AlvallalkozoWrapper { 
                Id = a.Id,
                Name = a.Nev,
                Kontaktok = a.Kontaktoks.Where(k => k.AlvallakozoId == a.Id).ToList(),
            }).ToList();
            return _subcontractors;
        }

        public List<AlvallalkozoWrapper> SearchByName(string filter)
        {
            if (_subcontractors == null )
            {
                _subcontractors = GetAll();
            }

            if (string.IsNullOrWhiteSpace(filter))
                return _subcontractors;

            var filteredSubs = _subcontractors.Where(a => a.Name.Contains(filter, System.StringComparison.OrdinalIgnoreCase)).ToList();
            return filteredSubs;
        }
    }
}
