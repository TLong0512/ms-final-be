using FluentValidation;
using MISA.Core.Dtos.EmployeeDtos;

namespace MISA.EmployeeManagementSystem.Api.Validators.EmployeeValidators
{
    public class EmployeeUpdateValidator : AbstractValidator<EmployeeUpdateDto>
    {
        public EmployeeUpdateValidator()
        {
            // EmployeeCode
            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Mã nhân viên là bắt buộc")
                .MaximumLength(25).WithMessage("Mã nhân viên không vượt quá 25 ký tự")
                .Matches(@"^NV[0-9]*$").WithMessage("Mã nhân viên phải bắt đầu bằng NV và chuỗi số");

            // FullName
            RuleFor(x => x.FullName)
                    .NotEmpty().WithMessage("Họ tên nhân viên là bắt buộc")
                    .MaximumLength(100);

            // DateOfBirth optional
            RuleFor(x => x.DateOfBirth)
                    .LessThan(DateOnly.FromDateTime(DateTime.Today))
                    .When(x => x.DateOfBirth.HasValue)
                    .WithMessage("Ngày sinh phải trước ngày hiện tại");

            // NationalCardId optional, chỉ số, max 25
            RuleFor(x => x.NationalCardId)
                    .MaximumLength(25)
                    .Matches(@"^\d+$").When(x => !string.IsNullOrEmpty(x.NationalCardId))
                    .WithMessage("CMND/CCCD phải là số");

            // NationalCardProvidedDate optional
            RuleFor(x => x.NationalCardProvidedDate)
                    .LessThan(DateOnly.FromDateTime(DateTime.Today))
                    .When(x => x.NationalCardProvidedDate.HasValue)
                    .WithMessage("Ngày cấp CMND/CCCD không hợp lệ");

            // NationalCardProvidedPlace optional, max 255
            RuleFor(x => x.NationalCardProvidedPlace)
                    .MaximumLength(255)
                    .When(x => !string.IsNullOrEmpty(x.NationalCardProvidedPlace));

            // Position optional, max 100
            RuleFor(x => x.Position)
                    .MaximumLength(100)
                    .When(x => !string.IsNullOrEmpty(x.Position));

            // Address optional, max 255
            RuleFor(x => x.Address)
                    .MaximumLength(255)
                    .When(x => !string.IsNullOrEmpty(x.Address));

            // Email optional, max 100, email format
            RuleFor(x => x.Email)
                    .MaximumLength(100)
                    .EmailAddress()
                    .WithMessage("Email không đúng định dạng")
                    .When(x => !string.IsNullOrEmpty(x.Email));

            // PhoneNumber optional, max 25, số
            RuleFor(x => x.PhoneNumber)
                    .MaximumLength(25)
                    .Matches(@"^\d+$").When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                    .WithMessage("Số điện thoại phải là số");

            // FixedPhoneNumber optional, max 25, số
            RuleFor(x => x.FixedPhoneNumber)
                    .MaximumLength(25)
                    .Matches(@"^\d+$").When(x => !string.IsNullOrEmpty(x.FixedPhoneNumber))
                    .WithMessage("Số điện thoại cố định phải là số");

            // BankNumber optional, max 25, số
            RuleFor(x => x.BankNumber)
                    .MaximumLength(25)
                    .Matches(@"^\d+$").When(x => !string.IsNullOrEmpty(x.BankNumber))
                    .WithMessage("Số tài khoản ngân hàng phải là số");

            // BankName optional, max 100
            RuleFor(x => x.BankName)
                    .MaximumLength(100)
                    .When(x => !string.IsNullOrEmpty(x.BankName));

            // BankBranch optional, max 255
            RuleFor(x => x.BankBranch)
                    .MaximumLength(255)
                    .When(x => !string.IsNullOrEmpty(x.BankBranch));

            // GenderId required
            RuleFor(x => x.GenderId)
                    .NotEmpty().WithMessage("Giới tính là bắt buộc")
                    .Must(g => Guid.TryParse(g.ToString(), out _))
                    .WithMessage("Giới tính không hợp lệ");

            // DepartmentId required
            RuleFor(x => x.DepartmentId)
                    .NotEmpty().WithMessage("Phòng ban là bắt buộc")
                    .Must(g => Guid.TryParse(g.ToString(), out _))
                    .WithMessage("Giới tính không hợp lệ");
        }
    }
}
