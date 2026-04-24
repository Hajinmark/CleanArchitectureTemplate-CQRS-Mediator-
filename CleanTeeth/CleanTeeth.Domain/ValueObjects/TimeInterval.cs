using CleanTeeth.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Domain.ValueObjects
{
    public record TimeInterval
    {
        public DateTime Start { get; }
        public DateTime End { get; }
        public TimeInterval(DateTime start, DateTime end)
        {
            if (start > end)
            {
                throw new BusinessRuleException("The start time cannot be after the end time of the appointment");
            }

            Start = start;
            End = end;
        }
    }
}
