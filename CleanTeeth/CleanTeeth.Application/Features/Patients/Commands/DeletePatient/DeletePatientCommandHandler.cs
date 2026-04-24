using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand>
    {
        private readonly IPatientRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public DeletePatientCommandHandler(IPatientRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public async Task Handle(DeletePatientCommand request)
        {

            var patient = await repository.GetById(request.Id);

            try
            {
                
                if (patient == null)
                    throw new NotFoundException();

                await repository.Delete(patient);
                await unitOfWork.Commit();
                
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
            

        }
    }
}
