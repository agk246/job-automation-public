namespace JobAutomation.Domain.Enums;

public enum ApplicationStatus
{
  Saved,
  Applied,
  Skipped,
  Error,
  Optimized,   // Resume was tailored for this job — ready to apply
  PhoneScreen,
  Interview,
  TechnicalTest,
  Offer,
  Rejected,
  Withdrawn
}
