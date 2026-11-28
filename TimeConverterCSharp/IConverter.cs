namespace TimeConverterCSharp
{
    public interface IConverter
    {
        /// <summary>
        /// Валидация даты/времени.
        /// </summary>
        /// <param name="year">Год.</param>
        /// <param name="month">Месяц.</param>
        /// <param name="day">День.</param>
        /// <param name="hours">Часов.</param>
        /// <param name="minutes">Минут.</param>
        /// <param name="seconds">Секунд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения валидны, иначе <see langword="false"/>.</returns>
        bool IsValidDateTime(int year, int month, int day, int hours, int minutes, int seconds);

        /// <summary>
        /// Корректная дата/время.
        /// </summary>
        /// <param name="year">Год.</param>
        /// <param name="month">Месяц.</param>
        /// <param name="day">День.</param>
        /// <param name="hours">Часов.</param>
        /// <param name="minutes">Минут.</param>
        /// <param name="seconds">Секунд.</param>
        /// <returns>Возвращает корректную дату/время значением <see langword="string" />.</returns>
        string CurrentDateTime(int year, int month, int day, int hours, int minutes, int seconds);

        /// <summary>
        /// Форматирование даты.
        /// </summary>
        /// <param name="target">Преобразуемая дата/время.</param>
        /// <returns>Возвращает корректную дату/время значением <see langword="string" />.</returns>
        string FormatRelative(ref DateTime target);
    }
}
