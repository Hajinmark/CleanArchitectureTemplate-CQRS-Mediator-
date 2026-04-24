using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, string>
    {
        private readonly IPatientRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public CreatePatientCommandHandler(IPatientRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;   
        }
        public async Task<string> Handle(CreatePatientCommand request)
        {
            var email = new Email(request.Email);
            var patient = await repository.IsExist(x => x.Email == email);

            if (patient == true)
                throw new EmailAlreadyExistsException("Email Already Exist");

            var data = new Patient
            (
                request.Name,
                email
            );

            try
            {
                await repository.Add(data);
                await unitOfWork.Commit();
                return "Successfully Inserted";
            }
            catch(Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
            
        }
    }
}
