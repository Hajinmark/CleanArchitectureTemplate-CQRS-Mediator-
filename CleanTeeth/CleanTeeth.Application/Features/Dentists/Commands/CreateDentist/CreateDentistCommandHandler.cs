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

namespace CleanTeeth.Application.Features.Dentists.Commands.CreateDentist
{
    public class CreateDentistCommandHandler : IRequestHandler<CreateDentistCommand, string>
    {
        private readonly IDentistRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public CreateDentistCommandHandler(IDentistRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(CreateDentistCommand request)
        {
            var dentist = await repository
                .IsExist(x => x.Email == new Email(request.Email));

            try
            {
                if (dentist)
                    throw new EmailAlreadyExistsException("Email Already Exist");

                var data = new Dentist(request.Name, new Email(request.Email));
                await repository.Add(data);
                await unitOfWork.Commit();
                return "Successfully Inserted";
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
