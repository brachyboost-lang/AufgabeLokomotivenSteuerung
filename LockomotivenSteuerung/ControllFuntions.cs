using System;
using static LockomotivenSteuerung.LokomotiveControll;

namespace LockomotivenSteuerung
{
    /// <summary>
    /// Diese Klasse enthält die Delegate-Felder für die drei Gleis-Prüfungen.
    ///
    /// AUFGABE:
    /// Implementiere die drei Methoden unten und weise sie den Delegate-Feldern zu.

    /// Prüfkriterien:
    ///   CheckTrackLength  → Passt die Lokomotive (train.Length) auf das Gleis (value = Gleislänge in m)?
    ///   CheckTrackWidth   → Hat die Lokomotive eine gültige Spurweite (train.Track zwischen 50 und 202)?
    ///   CheckControllerChip → Ist der Controller kein veralteter Chip? ("ANALOG-CHIP" gilt als veraltet)
    ///
    /// Gib für jede Prüfung eine aussagekräftige Konsolenausgabe aus (✓ oder ✗).
    /// </summary>
    public static class ControllFuntions
    {
        // -----------------------------------------------------------------------
        // Delegate-Felder – hier werden deine Methoden zugewiesen
        // -----------------------------------------------------------------------

        public static TargetTrackControll? CheckTrackLength = (train, value) => { 
                                                                                Console.WriteLine(
                                                                                    train.Length <= value 
                                                                                        ? $"OK\t- Lokomotive {train.Type} passt auf das Gleis ({train.Length}m)." 
                                                                                        : $"X\t- Lokomotive {train.Type} passt NICHT auf das Gleis.\tBenötigt min. {train.Length}m."
                                                                                             ); 
                                                                                };
                                                                                                                                    // ternäre operatoren ersetzen kein if-else, davor hatte ich: 
                                                                                                                                    //{ train.length <= value ? Console.WriteLine("passt") : Console.WriteLine("passt nicht") }
                                                                                                                                    // ternäre operatoren können nur Werte zurückgeben, aber keine Anweisungen ausführen. 100% verstanden hab ich es trotzdem noch nicht
        public static TargetTrackControll? CheckTrackWidth     = CheckTrackWidthMethod;
        public static TargetTrackControll? CheckControllerChip = CheckControllerChipMethod;

        // -----------------------------------------------------------------------
        // TODO: Implementiere die drei Methoden mit der richtigen Signatur
        //       und weise sie oben den Delegate-Feldern zu.
        //
        // Beispiel-Signatur (kopiere diese für alle drei):
        //
        //   public static void MeineMethode(Lokomotive train, int value)
        //   {
        //       // deine Logik hier
        //   }
        //
        // Zuweisung (z.B. im statischen Konstruktor oder in Program.cs):
        //
        //   CheckTrackLength = MeineMethode;
        //
        // -----------------------------------------------------------------------

        // PLATZ FÜR DEINE IMPLEMENTIERUNG:

        //obsolete
        //public static void CheckTrackLengthMethod(Lokomotive train, int value)
        //{
        //    if (train.Length <= value)
        //        Console.WriteLine($"OK\t- Lokomotive {train.Type} passt auf das Gleis ({train.Length}m).");
        //    else
        //        Console.WriteLine($"X\t- Lokomotive {train.Type} passt NICHT auf das Gleis.\tBenötigt min. {train.Length}m.");
        //}

        public static void CheckTrackWidthMethod(Lokomotive train, int value)
        { 
            if (train.Track >= 50 && train.Track <= 202)
                Console.WriteLine($"OK\t- Lokomotive {train.Type} hat eine gültige Spurweite ({train.Track}mm).");
            else
                Console.WriteLine($"X\t- Spurweite von Lokomotive {train.Type} ist außerhalb des erlaubten Bereichs 50-202mm (Lokomotive hat eine Spurweite von {train.Track}mm).");
        }

        public static void CheckControllerChipMethod(Lokomotive train, int value)
        {
            if (train.Controller.Contains("ANALOG"))
                Console.WriteLine($"X\t- Lokomotive {train.Type} verwendet einen veralteten Controller ({train.Controller}).\n\n");
            else
                Console.WriteLine($"OK\t- Lokomotive {train.Type} verwendet einen modernen Controller ({train.Controller}).\n\n");
        }

    }
}
