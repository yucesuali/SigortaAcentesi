using DevExpress.XtraScheduler.Localization;

namespace SigortaAcentesi.UI.Yerellestirme;

/// <summary>
/// Yenileme takvimindeki SchedulerControl'ün Türkçe metinleri: görünüm adları, önceki/sonraki randevu
/// düğmeleri, süre kısaltmaları ve uyarılar. Gün ve ay adları zaten Türkçe kültürden gelir.
/// </summary>
public sealed class TurkceTakvimYerellestirici : SchedulerLocalizer
{
    private static readonly Dictionary<SchedulerStringId, string> Metinler = new()
    {
        [SchedulerStringId.Caption_Appointment] = "{0} - Randevu",
        [SchedulerStringId.Caption_Event] = "{0} - Etkinlik",
        [SchedulerStringId.Caption_UntitledAppointment] = "Başlıksız",
        [SchedulerStringId.Caption_ReadOnly] = "[Salt okunur]",
        [SchedulerStringId.Caption_AllDay] = "Tüm gün",
        [SchedulerStringId.Caption_StartTime] = "Başlangıç: {0}",
        [SchedulerStringId.Caption_NAppointmentsAreSelected] = "{0} randevu seçildi",
        [SchedulerStringId.Caption_PrevAppointment] = "Önceki randevu",
        [SchedulerStringId.Caption_NextAppointment] = "Sonraki randevu",
        [SchedulerStringId.Caption_Free] = "Boş",
        [SchedulerStringId.Caption_Busy] = "Meşgul",
        [SchedulerStringId.Caption_Tentative] = "Kesin değil",
        [SchedulerStringId.Caption_WorkingElsewhere] = "Başka yerde çalışıyor",
        [SchedulerStringId.Caption_OutOfOffice] = "Ofis dışında",
        [SchedulerStringId.Caption_GroupByNone] = "Yok",
        [SchedulerStringId.Caption_GroupByDate] = "Tarih",
        [SchedulerStringId.Caption_WeekDaysEveryDay] = "Gün",
        [SchedulerStringId.Caption_WeekDaysWeekendDays] = "Hafta sonu günü",
        [SchedulerStringId.Caption_WeekDaysWorkDays] = "Hafta içi günü",
        [SchedulerStringId.Caption_WeekOfMonthFirst] = "İlk",
        [SchedulerStringId.Caption_WeekOfMonthSecond] = "İkinci",
        [SchedulerStringId.Caption_WeekOfMonthThird] = "Üçüncü",
        [SchedulerStringId.Caption_WeekOfMonthFourth] = "Dördüncü",
        [SchedulerStringId.Caption_WeekOfMonthLast] = "Son",
        [SchedulerStringId.Caption_PleaseSeeAbove] = "Lütfen yukarıya bakın",

        // Görünüm adları
        [SchedulerStringId.ViewDisplayName_Day] = "Günlük takvim",
        [SchedulerStringId.ViewDisplayName_WorkDays] = "İş haftası takvimi",
        [SchedulerStringId.ViewDisplayName_Week] = "Haftalık takvim",
        [SchedulerStringId.ViewDisplayName_Month] = "Aylık takvim",
        [SchedulerStringId.ViewDisplayName_FullWeek] = "Tam hafta takvimi",
        [SchedulerStringId.ViewDisplayName_Year] = "Yıllık takvim",
        [SchedulerStringId.ViewShortDisplayName_Day] = "Gün",
        [SchedulerStringId.ViewShortDisplayName_WorkDays] = "İş haftası",
        [SchedulerStringId.ViewShortDisplayName_Week] = "Hafta",
        [SchedulerStringId.ViewShortDisplayName_Month] = "Ay",
        [SchedulerStringId.ViewShortDisplayName_FullWeek] = "Tam hafta",
        [SchedulerStringId.ViewShortDisplayName_Year] = "Yıl",

        // Süre kısaltmaları
        [SchedulerStringId.Abbr_MinutesShort1] = "dk",
        [SchedulerStringId.Abbr_MinutesShort2] = "dk",
        [SchedulerStringId.Abbr_Minute] = "dakika",
        [SchedulerStringId.Abbr_Minutes] = "dakika",
        [SchedulerStringId.Abbr_HoursShort] = "sa",
        [SchedulerStringId.Abbr_Hour] = "saat",
        [SchedulerStringId.Abbr_Hours] = "saat",
        [SchedulerStringId.Abbr_DaysShort] = "g",
        [SchedulerStringId.Abbr_Day] = "gün",
        [SchedulerStringId.Abbr_Days] = "gün",
        [SchedulerStringId.Abbr_WeeksShort] = "hf",
        [SchedulerStringId.Abbr_Week] = "hafta",
        [SchedulerStringId.Abbr_Weeks] = "hafta",
        [SchedulerStringId.Abbr_Month] = "ay",
        [SchedulerStringId.Abbr_Months] = "ay",
        [SchedulerStringId.Abbr_Year] = "yıl",
        [SchedulerStringId.Abbr_Years] = "yıl",
        [SchedulerStringId.Format_TimeBeforeStart] = "Başlangıçtan {0} önce",
        [SchedulerStringId.Format_CopyOf] = "{0} kopyası",
        [SchedulerStringId.Format_CopyNOf] = "{1} kopyası ({0})",

        // Mesajlar
        [SchedulerStringId.Msg_Warning] = "Uyarı!",
        [SchedulerStringId.Msg_InternalError] = "İç hata!",
        [SchedulerStringId.Msg_IsNotValid] = "'{0}', '{1}' için geçerli bir değer değil",
        [SchedulerStringId.Msg_InvalidEndDate] = "Girdiğiniz tarih başlangıç tarihinden önce.",
        [SchedulerStringId.Msg_DateOutsideLimitInterval] = "Girdiğiniz tarih izin verilen aralığın dışında.",
        [SchedulerStringId.Msg_Conflict] = "Düzenlenen randevu başka randevularla çakışıyor.",
        [SchedulerStringId.Msg_InvalidAppointmentTime] = "Geçersiz randevu zamanı",
        [SchedulerStringId.Msg_SaveBeforeClose] = "Değişiklikler kaydedilsin mi?",
        [SchedulerStringId.Msg_WarningAppointmentDeleted] = "Randevu başka bir kullanıcı tarafından silindi.",
    };

    public override string Language => "Türkçe";

    public override string GetLocalizedString(SchedulerStringId id) =>
        Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
}
