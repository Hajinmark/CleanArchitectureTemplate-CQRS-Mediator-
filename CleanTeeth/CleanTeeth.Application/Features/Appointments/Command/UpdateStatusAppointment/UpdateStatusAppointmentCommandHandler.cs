using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Command.UpdateStatusAppointment
{
    public class UpdateStatusAppointmentCommandHandler : IRequestHandler<UpdateStatusAppointmentCommand, string>
    {
        private readonly IAppointmentRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public UpdateStatusAppointmentCommandHandler(IAppointmentRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(UpdateStatusAppointmentCommand request)
        {
            var appointnment = await repository.GetById(request.id);

            if (appointnment == null)
                throw new NotFoundException();

            try
            {
                appointnment.UpdateStatusComplete(request.Status);
                await repository.Update(appointnment);
                await unitOfWork.Commit();

                return "Successfully Updated";
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }

        }
    }
}
