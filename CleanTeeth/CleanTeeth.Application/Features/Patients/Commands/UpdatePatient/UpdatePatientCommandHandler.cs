using AutoMapper;
using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Commands.UpdatePatient
{
    public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, UpdatePatientDTO>
    {
        private readonly IPatientRepository repository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public UpdatePatientCommandHandler(IPatientRepository repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<UpdatePatientDTO> Handle(UpdatePatientCommand request)
        {
            var patient = await repository.GetById(request.Id);

            try
            {
                if (patient == null)
                    throw new NotFoundException();

                patient.UpdateName(request.Name);
                patient.UpdateEmail(new Email(request.Email));

                await repository.Update(patient);
                await unitOfWork.Commit();

                //return new UpdatePatientDTO()
                //{
                //    Id = request.Id,
                //    Name = request.Name,
                //    Email = request.Email
                //};

                return mapper.Map<UpdatePatientDTO>(patient);
            }

            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
