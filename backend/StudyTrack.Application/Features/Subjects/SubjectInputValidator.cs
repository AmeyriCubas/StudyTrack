using StudyTrack.Application.Common;

namespace StudyTrack.Application.Features.Subjects;

/// <summary>
/// Shared normalization and validation for subject inputs across create and update slices.
/// </summary>
internal static class SubjectInputValidator
{
    public static Result<(string Name, string? Code)> ValidateAndNormalize(
        string name,
        string? code)
    {
        var normalizedName = name.Trim();
        if (string.IsNullOrWhiteSpace(normalizedName) || normalizedName.Length > 150)
        {
            return Result<(string, string?)>.Failure(
                "Subject name is required and must not exceed 150 characters.",
                ErrorType.Validation);
        }

        var normalizedCode = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
        if (normalizedCode is not null && normalizedCode.Length > 30)
        {
            return Result<(string, string?)>.Failure(
                "Subject code must not exceed 30 characters.",
                ErrorType.Validation);
        }

        return Result<(string, string?)>.Success((normalizedName, normalizedCode));
    }
}
