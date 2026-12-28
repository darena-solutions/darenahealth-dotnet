
namespace DarenaHealth.Models.HR;

/// <summary>
/// Represents the MeasureFlag model for capturing various healthcare-related events for a patient as flags
/// </summary>
public class MeasureFlag
{
    /// <summary>
    /// Gets or sets a value indicating whether a hospice discharge has been detected.
    /// </summary>
    public bool HospiceDischarge { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the patient is receiving palliative care.
    /// </summary>
    public bool PalliativeCare { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the patient has been in long-term care for more than 90 days.
    /// </summary>
    public bool LongTermCareOver90Days { get; set; }
}
