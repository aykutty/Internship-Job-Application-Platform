using api.DTOs;
using api.Models;

namespace api.Utils.Mappers.Job;

public class JobApplicationMapper
{
    public static JobApplicationForm ToFormEntity(JobApplicationFormDto dto)
    {
        return new JobApplicationForm()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Adress = dto.Adress,

            AppliedPosition = dto.AppliedPosition,
            WorkingType = dto.WorkingType,
            ExtraInformation = dto.ExtraInformation,

            ReferenceFirstAndLastname = dto.ReferenceFirstandLastname,
            ReferencePosition = dto.ReferencePosition,
            ReferenceCompany = dto.ReferenceCompany,
            ReferencePhoneNumber = dto.ReferencePhoneNumber,
            ReferenceEmail = dto.ReferenceEmail

        };
    }
}