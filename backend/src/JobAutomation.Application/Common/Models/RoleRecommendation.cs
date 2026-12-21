using System;
using System.Collections.Generic;
using System.Text;

namespace JobAutomation.Application.Common.Models
{
  public record RoleRecommendation(
     string RoleKey,
     string DisplayName,
     int Confidence,
     List<string> MatchedSkills
 );
}
