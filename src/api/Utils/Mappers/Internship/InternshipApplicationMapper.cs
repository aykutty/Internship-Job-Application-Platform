using api.DTOs;
using api.Models;

namespace api.Utils.Mappers.Internship;

public class InternshipApplicationMapper
{
    public static InternshipApplicationForm ToFormEntity(InternshipApplicationFormDto dto)
    {
        return new InternshipApplicationForm()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Adress = dto.Adress,

            UniversityName = dto.UniversityName,
            Department = dto.Department,
            GPA = dto.GPA,
            GradeYear = dto.GradeYear,

            InternshipDepartment = dto.InternshipDepartment,
            InternshipStartDate = dto.InternshipStartDate.ToUniversalTime(),
            InternshipEndDate = dto.InternshipEndDate.ToUniversalTime(),
            InternshipDurationDays = dto.InternshipDurationDays,
            InternshipType = dto.InternshipType
        };
    }
}