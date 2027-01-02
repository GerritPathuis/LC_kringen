Imports System.IO
Imports System.Numerics
Imports System.Text


Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sb As New StringBuilder
        sb.AppendLine("Common @ 22MHz")
        sb.AppendLine("R= 3.3/47 Ohm")
        sb.AppendLine("C= 10/100 pF")
        TextBox27.Text = sb.ToString

        sb.Clear()
        sb.AppendLine("Parallel C= C1+C2+...+Cx")
        sb.AppendLine("Series 1/C= 1/C1+1/C2+...+1/Cx")
        TextBox15.Text = sb.ToString

        sb.Clear()
        sb.AppendLine("Z serie, Z parallel")
        sb.AppendLine("One is L and one is C")
        sb.AppendLine("The parallel sits at Rmax")
        sb.AppendLine("Impedance Piezo Cleaning element is 20-40 ohm at resonance upto 200 when mounted and loaded")
        sb.AppendLine("")
        TextBox44.Text = sb.ToString

        sb.Clear()
        sb.AppendLine("Use 2 caps for DC isolation of the coil")
        sb.AppendLine("If you split it into two capacitors, each capacitor must have twice the capacitance of the single calculated value ")
        sb.AppendLine("")
        sb.AppendLine("(since capacitors in series halve their total capacitance: 1/Ctotal = 1/C1 + 1/C2)")
        sb.AppendLine("")
        TextBox48.Text = sb.ToString

        sb.Clear()
        sb.AppendLine("Measurement on 50W Piezo elements")
        sb.AppendLine("Resonance= 28.14kHz")
        sb.AppendLine("At resonance Xl=Xc, 17.5 ohm remains")
        sb.AppendLine("Sinus at 28.14kHz, 86Vpp gives 50W")
        sb.AppendLine("Run near resonance for efficiency")
        sb.AppendLine("Run above resonance for ZVS")
        sb.AppendLine("Impedance Xc= 1/(2.pi.f.C) and or -jXc ")
        sb.AppendLine("|Z|= sqrt(R^2 + Xc^2)")
        sb.AppendLine("Reactance= Xl-Xc")
        sb.AppendLine("See Smith Chart")
        TextBox53.Text = sb.ToString

        With ComboBox1
            .Items.Clear()
            .Items.AddRange({"F", "mF", "uF", "nF", "pF"})
        End With

        With ComboBox3
            .Items.Clear()
            .Items.AddRange({"H", "mH", "uH", "nH", "pH"})
        End With

        'Capacity source ComboBox1 -> ComboBox2, ComboBox4
        Dim sourceItems_cap(ComboBox1.Items.Count - 1) As Object
        ComboBox1.Items.CopyTo(sourceItems_cap, 0)
        ComboBox2.Items.AddRange(sourceItems_cap)
        ComboBox4.Items.AddRange(sourceItems_cap)
        ComboBox1.SelectedIndex = 3 'nF
        ComboBox2.SelectedIndex = 4 'pF (Cm default 715)
        ComboBox4.SelectedIndex = 3 'nF

        'Inductance source ComboBox2-> ComboBox3, ComboBox5
        Dim sourceItems_ind(ComboBox3.Items.Count - 1) As Object
        ComboBox3.Items.CopyTo(sourceItems_ind, 0)
        ComboBox5.Items.AddRange(sourceItems_ind)
        ComboBox3.SelectedIndex = 1 'mH
        ComboBox5.SelectedIndex = 1 'mH

        '==== label corrections (designer labels are inconsistent with the code) ====
        '==== Tab 2 limits: wide enough for every unit (F...pF, H...pH) ====
        With NumericUpDown8                 'C
            .DecimalPlaces = 4
            .Maximum = 1000000D
            .Minimum = 0.0001D
        End With
        With NumericUpDown5                 'L
            .DecimalPlaces = 3
            .Maximum = 1000000D
            .Minimum = 0.0001D
        End With
        With NumericUpDown6                 'R
            .DecimalPlaces = 3
            .Maximum = 1000000D
            .Minimum = 0.0001D
        End With
        '==== PIEZO tab limits (same unit problem) ====
        For Each nud As NumericUpDown In {NumericUpDown33, NumericUpDown36, NumericUpDown34}   'C0, Cm, Lm
            nud.DecimalPlaces = 2
            nud.Maximum = 1000000D
            nud.Minimum = 0.0001D
        Next
        With NumericUpDown35                'Rm
            .DecimalPlaces = 2
            .Minimum = 0.001D
            .Maximum = 300D
        End With
        Label11.Text = "Ringing Frequency [MHz]"
        Label4.Text = "tr; Voltage rise [ns]"
        Label49.Text = "Frequency Power Supply [kHz]"
        Label74.Text = "Real power in transducer [W]"
        Label17.Text = "C, Cap [uF]"
        Label73.Text = "C parallel [uF]"
        Label75.Text = "C series [uF]"
        Label76.Text = "Capacitor [uF]"
        Label78.Text = "Capacitor [uF]"
        Label68.Text = "Capacitor [uF]"
        Label60.Text = "Capacitor [nF]"

        '==== sweep controls (PIEZO tab) ====
        With NumericUpDown41                'start [kHz]
            .DecimalPlaces = 1
            .Minimum = 0.1D
            .Maximum = 1000D
            .Value = 25D
        End With
        With NumericUpDown42                'stop [kHz]
            .DecimalPlaces = 1
            .Minimum = 0.1D
            .Maximum = 1000D
            .Value = 45D
        End With
        With NumericUpDown43                'points
            .DecimalPlaces = 0
            .Minimum = 10D
            .Maximum = 5000D
            .Value = 200D
        End With

        '==== note on tab 2: the four presets ====
        sb.Clear()
        sb.AppendLine("Presets, series RLC for 28 kHz:")
        sb.AppendLine("Opt1: 330 nF + 96 uH, 1 ohm (28.28 kHz)")
        sb.AppendLine("Opt2: 1.154 uF + 28 uH, 0.08 ohm (28.00 kHz), Coilcraft trafo primary 28 uH")
        sb.AppendLine("Opt3: 7.9 nF + 4.032 mH, 178 ohm (28.20 kHz)")
        sb.AppendLine("Opt4: 2.2 uF + 14.7 uH, 0.5 ohm (27.99 kHz)")
        TextBox13.Text = sb.ToString

        '==== note on the transformer matching tab ====
        sb.Clear()
        sb.AppendLine("Transformer matching, ideal transformer")
        sb.AppendLine("Side 1 = primary, side 2 = secondary, f = operating frequency")
        sb.AppendLine("")
        sb.AppendLine("1. Series RLC impedance of each side at f:")
        sb.AppendLine("   w = 2.pi.f")
        sb.AppendLine("   X = w.L - 1/(w.C)")
        sb.AppendLine("   |Z| = sqrt(R^2 + X^2)")
        sb.AppendLine("   Gives Z1 (side 1) and Z2 (side 2)")
        sb.AppendLine("")
        sb.AppendLine("2. Turns ratio:")
        sb.AppendLine("   n = n1/n2")
        sb.AppendLine("")
        sb.AppendLine("3. Impedance scales with the turns ratio squared:")
        sb.AppendLine("   Z2 referred to side 1 = Z2 . (n1/n2)^2")
        sb.AppendLine("")
        sb.AppendLine("Matched when Z1 = Z2 . (n1/n2)^2, so n1/n2 = sqrt(Z1/Z2)")
        sb.AppendLine("The turns ratio needed to match is shown in the 'Turns ratio n1/n2 to match' box")
        sb.AppendLine("Only the magnitudes are used, the phase is ignored")
        sb.AppendLine("Leakage inductance, magnetizing current and winding losses are not included")
        TextBox29.Text = sb.ToString
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click, TabPage1.Enter, NumericUpDown1.ValueChanged, NumericUpDown4.ValueChanged, NumericUpDown3.ValueChanged, NumericUpDown2.ValueChanged
        Dim I As Double = NumericUpDown2.Value      '[A]    
        Dim V As Double = NumericUpDown3.Value      '[V]
        Dim tr = NumericUpDown4.Value / 10 ^ 9      '[ns]->[s]
        Dim f = NumericUpDown1.Value * 10 ^ 6       '[MHz]->[Hz]

        'Guard against divide by zero (V, I, tr or f = 0 gives Infinity/NaN in the boxes)
        If V <= 0 OrElse I <= 0 OrElse tr <= 0 OrElse f <= 0 Then
            TextBox1.Text = ""
            TextBox2.Text = ""
            Return
        End If

        Dim C = I * tr / V                                 '[F] snubber capacitor: C = I.tr/V
        'Standard RC snubber method: Cs = 3.Cp (halves the ringing frequency), R = Z0 = sqrt(L/Cp) = 1/(2.pi.f.Cp)
        Dim Cp = C / 3                                     '[F] parasitic capacitance that causes the ringing
        Dim R = 1 / (2 * Math.PI * f * Cp)                 '[ohm] = 3/(2.pi.f.Cs)

        TextBox1.Text = (C * 10 ^ 12).ToString("F0")       '[pF]
        TextBox2.Text = R.ToString("F1")                   '[ohm]
        Label6.Text = "1u= 1000n= 1000000p"
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click, NumericUpDown9.ValueChanged, NumericUpDown10.ValueChanged
        Dim L = NumericUpDown9.Value / 10 ^ 6           '[uH]->[H]    
        Dim C = NumericUpDown10.Value / 10 ^ 6          '[uF]->[F]

        Dim f = 1 / (2 * Math.PI * Math.Sqrt(L * C))       '[Hz]

        TextBox4.Text = (f / 1000).ToString("F1")          '[kHz]
        TextBox32.Text = (f / 1000).ToString("F1")          '[kHz]
        TextBox5.Text = "https://www.wa4dsy.net/filter/filterdesign.html"
        Label15.Text = "1u= 1000n= 1000000p"
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click, NumericUpDown11.ValueChanged, NumericUpDown14.ValueChanged, NumericUpDown13.ValueChanged, NumericUpDown37.ValueChanged
        Dim I = NumericUpDown11.Value           '[A] current through the wire   
        Dim Diam = NumericUpDown14.Value        '[mm] wire diameter   
        Dim Length = NumericUpDown13.Value      '[m] wire length 
        Dim Area = Math.PI / 4 * Diam ^ 2       '[mm2] wire cross-sectional area
        Dim Temp = CDbl(NumericUpDown37.Value)  '[C] copper temperature
        Dim ro = 0.01724 * (1 + 0.00393 * (Temp - 20))   '[ohm*mm2/m] copper, 0.01724 @20C, +0.393 %/K (DC value, no skin effect)

        Dim R = ro * Length / Area              '[ohm]
        Dim powLoss = I * I * R                 '[W] power loss in the wire

        TextBox6.Text = powLoss.ToString("F1")  '[W] power loss in the wire
        TextBox7.Text = R.ToString("F3")        '[ohm] wire resistance
        TextBox8.Text = Area.ToString("F2")     '[mm2] cross section area of the wire
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click, NumericUpDown5.ValueChanged, NumericUpDown6.ValueChanged, NumericUpDown8.ValueChanged, NumericUpDown12.ValueChanged, NumericUpDown16.ValueChanged, NumericUpDown15.ValueChanged, ComboBox3.SelectedIndexChanged, ComboBox4.SelectedIndexChanged
        Dim C As Double          '[F]
        Dim L As Double          '[H]

        '==== C unit conversion ====   
        If ComboBox4.SelectedItem IsNot Nothing Then
            C = ConvertCapacitance(NumericUpDown8.Value, ComboBox4.SelectedItem.ToString)
        Else
            Return
        End If

        '==== L unit conversion ====   
        If ComboBox3.SelectedItem IsNot Nothing Then
            L = ConvertInductance(NumericUpDown5.Value, ComboBox3.SelectedItem.ToString)
        Else
            Return
        End If

        Dim R = NumericUpDown6.Value                    '[ohm]

        Dim fr = NumericUpDown12.Value                  '[Hz]
        Dim Pow = NumericUpDown15.Value                 '[W]
        Dim vac = NumericUpDown16.Value                 '[V]
        Dim Qfac As Double                              '[-]

        If L > 0 AndAlso C > 0 AndAlso R > 0 Then
            Dim omega = 1 / Math.Sqrt(L * C)            '[rad/s]
            Dim f = omega / (2 * Math.PI)               '[Hz]
            Dim xl = omega * L                          '[ohm]
            Dim xc = 1 / (omega * C)                    '[ohm]
            Dim z = Math.Sqrt(R ^ 2 + (xl - xc) ^ 2)    '[ohm] (= R at resonance)
            Dim phase = Math.Atan((xl - xc) / R) * 180 / Math.PI '[degree]
            Dim q As Double = 0
            If L > 0 Then q = 1 / (R * Math.Sqrt(C / L)) '[-]
            '====== Actual numbers ======
            Dim xcAct = 1 / (2 * Math.PI * fr * C)              '[ohm]
            Dim xlAct = 2 * Math.PI * fr * L                    '[ohm]
            Dim zAct = Math.Sqrt(R ^ 2 + (xlAct - xcAct) ^ 2)   '[ohm]
            Dim phaseAct = Math.Atan((xlAct - xcAct) / R) * 180 / Math.PI '[degree] 
            '====== Power, Current ======
            Dim iResonant As Decimal = 0                   '[A] I = P/Vrms (vac is RMS, e.g. 220 Vac)
            If vac > 0 Then iResonant = Pow / vac          'Decimal / 0 throws DivideByZeroException

            TextBox17.Text = omega.ToString("F0")           '[rad/s]
            TextBox9.Text = f.ToString("F0")                '[Hz]
            TextBox10.Text = xc.ToString("F2")              '[ohm]
            TextBox11.Text = xl.ToString("F2")              '[ohm]
            TextBox12.Text = z.ToString("F1")               '[ohm]
            TextBox14.Text = phase.ToString("F1")           '[degree]
            TextBox16.Text = q.ToString("F1")               '[-]
            '====== Actual numbers ======
            TextBox22.Text = xcAct.ToString("F0")           '[ohm] Xc at actual frequency
            TextBox21.Text = xlAct.ToString("F0")           '[ohm] XL at actual frequency
            TextBox20.Text = zAct.ToString("F1")            '[ohm] actual at fact
            TextBox18.Text = phaseAct.ToString("F1")        '[degree] actual at fact   
            '====== Actual numbers ======
            TextBox19.Text = iResonant.ToString("F1")       '[A] resonant current at given power and voltage

            '====== Q factor ======
            Qfac = 1.0 / R * Math.Sqrt(L / C)
            TextBox23.Text = (C * 10 ^ 6).ToString("F1")    '[uF] 
            TextBox24.Text = (L * 10 ^ 6).ToString("F1")            '[uH]
            TextBox25.Text = R.ToString("F2")                       '[ohm] 
            TextBox26.Text = Qfac.ToString("F1")                    '[-]   
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click, TabPage5.Enter, NumericUpDown32.ValueChanged, NumericUpDown31.ValueChanged
        Dim C1 = NumericUpDown31.Value                  '[uF]
        Dim C2 = NumericUpDown32.Value                  '[uF]

        If C1 <= 0 Then C1 = 0.0000001
        If C2 <= 0 Then C2 = 0.0000001

        Dim Cseries = 1 / (1 / C1 + 1 / C2)    '[uF]
        Dim Cparallel = C1 + C2                    '[uF]
        TextBox52.Text = Cseries.ToString("F2")
        TextBox54.Text = Cparallel.ToString("F2")
    End Sub

    Private Sub HighlightPreset(active As Button)
        'Active preset button green, the others white
        For Each b As Button In {Button6, Button7, Button8, Button9}
            b.UseVisualStyleBackColor = False
            b.BackColor = If(b Is active, Color.LightGreen, Color.White)
        Next
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' For 28 kHz Piezo
        HighlightPreset(Button6)
        ComboBox4.SelectedIndex = 3       'nF
        ComboBox3.SelectedIndex = 2       'uH
        NumericUpDown8.Value = 330        'nF (0.33 uF)
        NumericUpDown5.Value = 96         'L[uH]->[H]
        NumericUpDown6.Value = 1.0        'R [ohm]
        NumericUpDown12.Value = 28277     'f [Hz] (resonance of 330 nF / 96 uH)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        ' For 28 kHz Piezo
        HighlightPreset(Button7)
        ComboBox4.SelectedIndex = 2       'uF
        ComboBox3.SelectedIndex = 2       'uH
        NumericUpDown8.Value = 1.154      'uF
        NumericUpDown5.Value = 28.0       'L[uH]->[H] Coil craft Trafo primairy 28uH
        NumericUpDown6.Value = 0.08       'R [ohm]
        NumericUpDown12.Value = 28000     'f [Hz]
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        ' For 28 kHz Piezo
        HighlightPreset(Button8)
        ComboBox4.SelectedIndex = 3       'nF
        ComboBox3.SelectedIndex = 2       'uH
        NumericUpDown8.Value = 7.9        'nF (0.0079 uF; below NumericUpDown8 minimum in uF)
        NumericUpDown5.Value = 4032       'L[uH]->[H]
        NumericUpDown6.Value = 178        'R [ohm]
        NumericUpDown12.Value = 28200     'f [Hz]
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        ' For 28 kHz Piezo
        HighlightPreset(Button9)
        ComboBox4.SelectedIndex = 2       'uF
        ComboBox3.SelectedIndex = 2       'uH
        NumericUpDown8.Value = 2.2        'uF
        NumericUpDown5.Value = 14.7       'L[uH]->[H]
        NumericUpDown6.Value = 0.5        'R [ohm]
        NumericUpDown12.Value = 27987     'f [Hz] (resonance of 2.2 uF / 14.7 uH)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click, NumericUpDown20.ValueChanged, NumericUpDown19.ValueChanged, NumericUpDown17.ValueChanged, NumericUpDown18.ValueChanged, NumericUpDown21.ValueChanged, NumericUpDown22.ValueChanged, NumericUpDown23.ValueChanged, NumericUpDown24.ValueChanged, NumericUpDown44.ValueChanged
        ImpedanceMatching()
    End Sub

    'Output box for the turns ratio that matches side 1 to side 2.
    'Uses a TextBox named TextBoxTurnsMatch if the designer has one; otherwise it is created under TextBoxZ2SerieRef.
    Private TurnsMatchBox As TextBox


    ' Magnitude of a series R-L-C branch [ohm]
    Private Shared Function ZSeriesRLC(R As Double, L As Double, C As Double, w As Double) As Double
        If w <= 0 Then Return Double.NaN
        If C <= 0 Then Return Double.NaN
        Dim x = w * L - 1 / (w * C)
        Return Math.Sqrt(R * R + x * x)
    End Function

    Private Sub ImpedanceMatching()
        Dim c1 = CDbl(NumericUpDown18.Value) / 10 ^ 9     '[nF]->[F]
        Dim c2 = CDbl(NumericUpDown24.Value) / 10 ^ 9     '[nF]->[F]
        Dim L1 = CDbl(NumericUpDown17.Value) / 10 ^ 6     '[uH]->[H]
        Dim L2 = CDbl(NumericUpDown23.Value) / 10 ^ 6     '[uH]->[H]
        Dim R1 = CDbl(NumericUpDown19.Value)              '[ohm]
        Dim R2 = CDbl(NumericUpDown22.Value)              '[ohm]
        Dim f1 = CDbl(NumericUpDown44.Value) * 10 ^ 3     '[Hz]
        Dim nTurns1 = CDbl(NumericUpDown20.Value)         '[-] turns side 1
        Dim nTurns2 = CDbl(NumericUpDown21.Value)         '[-] turns side 2

        Dim w = 2 * Math.PI * f1                          '[rad/s]
        If w <= 0 Then Return

        Dim zs1 = ZSeriesRLC(R1, L1, c1, w)             '[ohm]Primairy Side 
        Dim zs2 = ZSeriesRLC(R2, L2, c2, w)             '[ohm]Secondary Side 

        TextBox28.Text = zs1.ToString("F1")
        TextBox31.Text = zs2.ToString("F1")

        'Turns ratio that matches the two sides: Z1 = Z2.(n1/n2)^2  ->  n1/n2 = sqrt(Z1/Z2)
        Dim ww = Math.Sqrt(zs1 / zs2)

        If ww > 0 Then
            TextBox30.Text = ww.ToString("F3")
        Else
            TextBox30.Text = ""
        End If


        ' Transformer: impedance of side 2 referred to side 1 = Z2 * (n1/n2)^2
        If nTurns1 > 0 AndAlso nTurns2 > 0 Then
            Dim ratio = nTurns1 / nTurns2                        'n1/n2 [-]
            Dim k = ratio * ratio                                'impedance ratio [-]
            TextBoxTurnsRatio.Text = ratio.ToString("F3")
            TextBoxZ2SerieRef.Text = (zs2 * k).ToString("F1")     '[ohm]
        Else
            TextBoxTurnsRatio.Text = ""
            TextBoxZ2SerieRef.Text = ""
        End If
    End Sub
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click, NumericUpDown29.ValueChanged, NumericUpDown26.ValueChanged, NumericUpDown25.ValueChanged
        NetworkMatching()
    End Sub
    Private Sub NetworkMatching()
        'based on https://www.youtube.com/watch?v=-_T587mucaI
        ' https://www.youtube.com/watch?v=cW1Qn0DQwJM
        ' https://www.youtube.com/watch?v=-cG8Q1Mgrtc

        'Matching network impedance for Rmin to Rmax at frequency f
        Dim f = NumericUpDown25.Value * 10 ^ 3      '[Hz]
        Dim R1 = NumericUpDown26.Value              '[ohm]
        Dim R2 = NumericUpDown29.Value              '[ohm]

        If f > 0 AndAlso R1 > 0 AndAlso R2 > 0 AndAlso R1 <> R2 Then   'equal R: no matching network needed
            Dim R_low As Double = Math.Min(R1, R2)
            Dim R_high As Double = Math.Max(R1, R2)

            Dim omg = 2 * Math.PI * f                   '[rad/s]
            Dim Q = Math.Sqrt(R_high / R_low - 1)       '[-]
            Dim Xs = Q * R_low
            Dim Xp = R_high / Q

            Dim Ls = Xs / omg * 10 ^ 6          '[uH] series
            Dim Lp = Xp / omg * 10 ^ 6          '[uH] parallel

            Dim Cs = 1 / (omg * Xs) * 10 ^ 6    '[uF] series
            Dim Cp = 1 / (omg * Xp) * 10 ^ 6    '[uF] parallel


            TextBox49.Text = R_high.ToString     '[ohm]
            TextBox50.Text = R_low.ToString      '[ohm]

            TextBox39.Text = Q.ToString("F3")    '[-]

            TextBox40.Text = (Lp).ToString("F1") '[uH] parallel
            TextBox41.Text = (Cs).ToString("F3") '[uF] series

            TextBox42.Text = (Cp).ToString("F3") '[uF] parallel
            TextBox43.Text = (Ls).ToString("F1") '[uH] series
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click, NumericUpDown28.ValueChanged, NumericUpDown30.ValueChanged, NumericUpDown45.ValueChanged, NumericUpDown46.ValueChanged, TabPage8.Enter, NumericUpDown47.ValueChanged
        Dim f_pri = NumericUpDown30.Value * 10 ^ 3    '[kHz]->[Hz]
        Dim L_pri = NumericUpDown28.Value / 10 ^ 6    '[uH]->[H]
        Dim L_sec = NumericUpDown45.Value / 10 ^ 6    '[nH]->[H]
        Dim C_sec = NumericUpDown46.Value / 10 ^ 9    '[nF]->[F]
        Dim C_option = NumericUpDown47.Value / 10 ^ 9    '[nF]->[F]

        'capacance of the secondary side is in parallel to C_sec    
        Dim C_sec_total = C_sec + C_option

        If f_pri <= 0 OrElse L_pri <= 0 Then Return
        Dim c_pri = 1 / (4 * Math.PI ^ 2 * f_pri ^ 2 * L_pri)           '[F]
        TextBox46.Text = (c_pri * 10 ^ 9).ToString("F1")                '[nF] series
        TextBox47.Text = (c_pri * 10 ^ 6).ToString("F3")                '[uF] series

        Dim f_sec = 1 / (2 * Math.PI * Math.Sqrt(L_sec * C_sec_total))  '[Hz]
        TextBox37.Text = (f_sec / 1000).ToString("F2")                  '[kHz] series   
    End Sub
    Public Shared Function ConvertCapacitance(value As Double, unit As String) As Double
        Select Case unit
            Case "F"
                Return value * 1
            Case "mF"
                Return value * 10 ^ -3
            Case "uF"
                Return value * 10 ^ -6
            Case "nF"
                Return value * 10 ^ -9
            Case "pF"
                Return value * 10 ^ -12
            Case Else
                Throw New ArgumentException("Invalid capacitance unit.")
        End Select
    End Function
    Public Shared Function ConvertInductance(value As Double, unit As String) As Double
        Select Case unit
            Case "H"
                Return value * 1
            Case "mH"
                Return value * 10 ^ -3
            Case "uH"
                Return value * 10 ^ -6
            Case "nH"
                Return value * 10 ^ -9
            Case "pH"
                Return value * 10 ^ -12
            Case Else
                Throw New ArgumentException("Invalid inductance unit.")
        End Select
    End Function

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click, NumericUpDown38.ValueChanged, NumericUpDown39.ValueChanged, NumericUpDown40.ValueChanged, NumericUpDown27.ValueChanged, NumericUpDown34.ValueChanged, NumericUpDown7.ValueChanged, NumericUpDown36.ValueChanged, ComboBox1.SelectedIndexChanged, NumericUpDown35.ValueChanged, NumericUpDown33.ValueChanged, TabPage9.Enter, ComboBox2.SelectedIndexChanged, ComboBox5.SelectedIndexChanged
        CalcTransducer()
    End Sub
    Private Sub CalcTransducer()
        Dim p As PiezoParams
        If Not TryGetPiezoParams(p) Then Return

        Dim freq = NumericUpDown7.Value * 10 ^ 3   '[Hz] frequency of the piezo
        If freq <= 0 Then Return
        Dim w = 2 * Math.PI * freq                 '[rad/s]
        Dim Zc0 = 1 / (w * p.C0)                   '[Ohm] reactance of C0 at freq
        Dim Zc1 = 1 / (w * p.Cm)                   '[Ohm] reactance of Cm at freq
        Dim ZL = w * p.Lm                          '[Ohm] reactance of Lm at freq
        Dim Quality = ZL / p.Rm                    '[-] Quality factor
        Label79.Text = Zc0.ToString("F0") & " ohm"
        Label80.Text = Zc1.ToString("F0") & " ohm"
        Label81.Text = ZL.ToString("F0") & " ohm"

        Dim res = PiezoAt(freq, p)
        '------- nat frequency transducers ----

        Dim fr_series = 1 / (2 * Math.PI * Math.Sqrt(p.Lm * p.Cm))   '[Hz] series resonance fs
        Dim fr_paral = fr_series * Math.Sqrt(1 + p.Cm / p.C0)        '[Hz] parallel resonance fp

        TextBox36.Text = Quality.ToString("F1")   '[-] Quality factor
        TextBox38.Text = res.Zpiezo.Magnitude.ToString("F0")     '[ohm] |Z| transducer at drive frequency
        TextBox51.Text = res.Ppiezo.ToString("F1")      '[W] real power in the transducer
        TextBox55.Text = res.Z1.Magnitude.ToString("F0")        '[ohm] |Z| of motional LCR leg
        TextBox56.Text = (fr_series / 1000).ToString("F")   '[kHz] series LCR leg
        TextBox57.Text = (fr_paral / 1000).ToString("F1")   '[kHz] Parallel leg

        'Effect of the drive circuit
        TextBox60.Text = res.Ztotal.Magnitude.ToString("F1")   '[ohm] drive circuit + transducer
        TextBox61.Text = res.Itot.Magnitude.ToString("F2")     '[A rms] source current
        TextBox62.Text = res.Vpiezo.Magnitude.ToString("F1")   '[V rms] across the transducer

        Dim phaseTot = res.Ztotal.Phase * 180 / Math.PI            '[degree]
        TextBox33.Text = phaseTot.ToString("F1")
        ShowZvsIndicator(phaseTot)
    End Sub

    '==== ZVS indicator: phase of the total load seen by the source (+ = inductive = current lags voltage) ====
    Private Sub ShowZvsIndicator(phaseTot As Double)
        If phaseTot > 3 Then
            Label96.Text = "Inductive: ZVS possible"
            Label96.ForeColor = Color.Green
        ElseIf phaseTot < -3 Then
            Label96.Text = "Capacitive: no ZVS (hard switching)"
            Label96.ForeColor = Color.Red
        Else
            Label96.Text = "Near resonance: ZVS marginal"
            Label96.ForeColor = Color.DarkOrange
        End If
    End Sub

    'Reads the BVD transducer and the series drive circuit from the form (SI units).
    'False when a unit box is empty or C0, Cm or Lm is not positive.
    Private Function TryGetPiezoParams(ByRef p As PiezoParams) As Boolean
        If ComboBox1.SelectedItem Is Nothing OrElse ComboBox2.SelectedItem Is Nothing OrElse ComboBox5.SelectedItem Is Nothing Then Return False

        p.C0 = ConvertCapacitance(NumericUpDown33.Value, ComboBox1.SelectedItem.ToString)
        p.Cm = ConvertCapacitance(NumericUpDown36.Value, ComboBox2.SelectedItem.ToString)
        p.Lm = ConvertInductance(NumericUpDown34.Value, ComboBox5.SelectedItem.ToString)
        p.Rm = CDbl(NumericUpDown35.Value)                          '[ohm] motional resistance R1
        '-------- series drive circuit (NUD38 C [uF], NUD39 L [uH], NUD40 R [ohm]); C = 0 means no series capacitor ----
        p.Cd = CDbl(NumericUpDown38.Value) / 10 ^ 6                 '[uF]->[F]
        p.Ld = CDbl(NumericUpDown39.Value) / 10 ^ 6                 '[uH]->[H]
        p.Rd = CDbl(NumericUpDown40.Value)                          '[ohm]
        p.Vrms = CDbl(NumericUpDown27.Value) / (2 * Math.Sqrt(2))   '[V] RMS source voltage from Vpp

        Return p.C0 > 0 AndAlso p.Cm > 0 AndAlso p.Lm > 0
    End Function

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        SweepPiezo()
    End Sub

    'Frequency sweep of the piezo (BVD model + series drive circuit), ScottPlot 5 on FormsPlot1
    Private Sub SweepPiezo()
        Dim p As PiezoParams
        If Not TryGetPiezoParams(p) Then Return

        Dim fStart = CDbl(NumericUpDown41.Value)        '[kHz]
        Dim fStop = CDbl(NumericUpDown42.Value)         '[kHz]
        Dim n = CInt(NumericUpDown43.Value)
        If fStart <= 0 OrElse fStop <= fStart OrElse n < 2 Then Return

        Dim fk(n - 1) As Double             '[kHz]
        Dim zPiezo(n - 1) As Double         '[ohm] transducer
        Dim zTotal(n - 1) As Double         '[ohm] drive circuit + transducer
        Dim pPiezo(n - 1) As Double         '[W]
        Dim iMax As Integer = 0

        For i As Integer = 0 To n - 1
            fk(i) = fStart + (fStop - fStart) * i / (n - 1)
            Dim r = PiezoAt(fk(i) * 1000, p)
            zPiezo(i) = r.Zpiezo.Magnitude
            zTotal(i) = r.Ztotal.Magnitude
            pPiezo(i) = r.Ppiezo
            If pPiezo(i) > pPiezo(iMax) Then iMax = i
        Next

        TextBox58.Text = fk(iMax).ToString("F2")        '[kHz] frequency of maximum power
        TextBox59.Text = pPiezo(iMax).ToString("F1")    '[W] maximum power

        Dim plt = FormsPlot1.Plot
        plt.Clear()

        Dim s1 = plt.Add.Scatter(fk, zPiezo)
        s1.LegendText = "|Z| transducer [ohm]"
        s1.Color = ScottPlot.Colors.Blue
        s1.MarkerSize = 0

        Dim s2 = plt.Add.Scatter(fk, zTotal)
        s2.LegendText = "|Z| total with drive circuit [ohm]"
        s2.Color = ScottPlot.Colors.Green
        s2.MarkerSize = 0

        Dim s3 = plt.Add.Scatter(fk, pPiezo)            'power on the right axis
        s3.LegendText = "Power in transducer [W]"
        s3.Color = ScottPlot.Colors.Red
        s3.MarkerSize = 0
        s3.Axes.YAxis = plt.Axes.Right

        'Markers: series resonance fs, parallel resonance fp, operating frequency
        Dim yMax = Math.Max(zPiezo.Max(), zTotal.Max())
        Dim fsK = 1 / (2 * Math.PI * Math.Sqrt(p.Lm * p.Cm)) / 1000            '[kHz]
        Dim fpK = fsK * Math.Sqrt(1 + p.Cm / p.C0)                              '[kHz]
        Dim fOp = CDbl(NumericUpDown7.Value)                                    '[kHz]
        AddVLine(plt, fsK, yMax, fStart, fStop, "fs", ScottPlot.Colors.Orange)
        AddVLine(plt, fpK, yMax, fStart, fStop, "fp", ScottPlot.Colors.Purple)
        AddVLine(plt, fOp, yMax, fStart, fStop, "operating", ScottPlot.Colors.Black)

        plt.XLabel("Frequency [kHz]")
        plt.Axes.Left.Label.Text = "|Z| [ohm]"
        plt.Axes.Right.Label.Text = "Power [W]"
        plt.ShowLegend()
        plt.Axes.AutoScale()
        FormsPlot1.Refresh()
    End Sub

    'Vertical marker line as a 2-point scatter (left axis), only when x lies inside the sweep range
    Private Sub AddVLine(plt As ScottPlot.Plot, x As Double, yMax As Double, xMin As Double, xMax As Double,
                         legend As String, col As ScottPlot.Color)
        If x < xMin OrElse x > xMax Then Return
        Dim m = plt.Add.Scatter({x, x}, {0.0, yMax})
        m.LegendText = legend & " = " & x.ToString("F2") & " kHz"
        m.Color = col
        m.MarkerSize = 0
    End Sub

    Private Structure PiezoResult
        Public Z1 As Complex            '[ohm] motional leg Rm + j(XL - Xc)
        Public Zpiezo As Complex        '[ohm] transducer (motional leg parallel C0)
        Public Ztotal As Complex        '[ohm] series drive circuit + transducer
        Public Itot As Complex          '[A rms] source current
        Public Vpiezo As Complex        '[V rms] voltage across the transducer
        Public Ppiezo As Double         '[W] real power in the transducer
    End Structure

    'Inputs of the BVD model and its series drive circuit, all in SI units
    Private Structure PiezoParams
        Public C0 As Double             '[F] clamped capacitance
        Public Cm As Double             '[F] motional capacitance
        Public Lm As Double             '[H] motional inductance
        Public Rm As Double             '[ohm] motional resistance
        Public Cd As Double             '[F] series drive capacitor (0 = none)
        Public Ld As Double             '[H] series drive inductor
        Public Rd As Double             '[ohm] series drive resistance
        Public Vrms As Double           '[V rms] source voltage
    End Structure

    'BVD model + series drive circuit (Rd, Ld, Cd) at one frequency; also used for a frequency sweep
    Private Function PiezoAt(freq As Double, p As PiezoParams) As PiezoResult
        Dim r As New PiezoResult
        Dim w = 2 * Math.PI * freq
        r.Z1 = New Complex(p.Rm, w * p.Lm - 1 / (w * p.Cm))
        Dim Y As Complex = 1 / r.Z1 + New Complex(0, w * p.C0)
        r.Zpiezo = 1 / Y
        Dim xd = w * p.Ld
        If p.Cd > 0 Then xd -= 1 / (w * p.Cd)
        Dim Zd As New Complex(p.Rd, xd)
        r.Ztotal = Zd + r.Zpiezo
        r.Itot = p.Vrms / r.Ztotal
        r.Vpiezo = r.Itot * r.Zpiezo
        r.Ppiezo = r.Itot.Magnitude ^ 2 * r.Zpiezo.Real
        Return r
    End Function

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        ' Standard values for 28.12kHz Piezo, 50W Claude 
        NumericUpDown33.Value = 4.34        '4.34nF, C0
        NumericUpDown36.Value = 606         '606pF, Cm
        NumericUpDown34.Value = 52.8        '52.8mH, Lm
        NumericUpDown35.Value = 17.5        '17.5 ohm, Rm
        NumericUpDown27.Value = 86          '86 Vpp
        NumericUpDown7.Value = 28.14209     '28.14209 kHz

        ComboBox1.SelectedIndex = 3 'nF
        ComboBox2.SelectedIndex = 4 'pF
        ComboBox5.SelectedIndex = 1 'mH
        CalcTransducer()
    End Sub

    '==================== Project save / load (JSON) ====================
    'Folder for the project files; file name = name_tag_user_yyMMdd_HHmm.json
    Private Const ProjectFolder As String = "C:\Piezo_calc\Piezo_projects"

    'Save: all NumericUpDown values and ComboBox units + project name (TextBox34) and tag (TextBox35)
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Try
            Dim inputs As New SortedDictionary(Of String, String)
            CollectInputs(Me, inputs)

            Dim projName = TextBox34.Text.Trim
            Dim projTag = TextBox35.Text.Trim

            Dim lines As New List(Of String) From {
                JsonPair("FileType", "PiezoCalc"),
                JsonPair("ProjectName", projName),
                JsonPair("ProjectTag", projTag),
                JsonPair("SavedBy", Environment.UserName),
                JsonPair("SavedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            }
            For Each kv In inputs
                lines.Add(JsonPair(kv.Key, kv.Value))
            Next
            Dim json = "{" & vbCrLf & String.Join("," & vbCrLf, lines) & vbCrLf & "}"

            Dim parts As New List(Of String)
            If projName <> "" Then parts.Add(projName)
            If projTag <> "" Then parts.Add(projTag)
            parts.Add(Environment.UserName)
            parts.Add(DateTime.Now.ToString("yyMMdd_HHmm"))
            Dim fileName = SafeFileName(String.Join("_", parts)) & ".json"

            Directory.CreateDirectory(ProjectFolder)
            Dim fullPath = Path.Combine(ProjectFolder, fileName)
            File.WriteAllText(fullPath, json, New UTF8Encoding(False))
            MessageBox.Show("Saved: " & fullPath, "Piezo project", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message, "Piezo project", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Retrieve: pick a project file, restore units first, then values, then recalculate everything
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Try
            Using dlg As New OpenFileDialog
                dlg.InitialDirectory = If(Directory.Exists(ProjectFolder), ProjectFolder, "")
                dlg.Filter = "Piezo project (*.json)|*.json"
                If dlg.ShowDialog() <> DialogResult.OK Then Return

                Dim d = ParseFlatJson(File.ReadAllText(dlg.FileName, Encoding.UTF8))
                Dim fileType As String = Nothing
                If Not d.TryGetValue("FileType", fileType) OrElse fileType <> "PiezoCalc" Then
                    MessageBox.Show("This is not a piezo project file.", "Piezo project", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ApplyInputs(Me, d, True)        'ComboBox units first
                ApplyInputs(Me, d, False)       'then the NumericUpDown values
                Dim projText As String = Nothing
                If d.TryGetValue("ProjectName", projText) Then TextBox34.Text = projText
                If d.TryGetValue("ProjectTag", projText) Then TextBox35.Text = projText

                'recalculate every tab (direct calls: PerformClick does nothing on tabs that are not shown)
                Button1_Click(Nothing, EventArgs.Empty)
                Button2_Click(Nothing, EventArgs.Empty)
                Button3_Click(Nothing, EventArgs.Empty)
                Button4_Click(Nothing, EventArgs.Empty)
                Button5_Click(Nothing, EventArgs.Empty)
                Button10_Click(Nothing, EventArgs.Empty)
                Button11_Click(Nothing, EventArgs.Empty)
                Button12_Click(Nothing, EventArgs.Empty)
                Button13_Click(Nothing, EventArgs.Empty)
                Button15_Click(Nothing, EventArgs.Empty)
            End Using
        Catch ex As Exception
            MessageBox.Show("Load failed: " & ex.Message, "Piezo project", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CollectInputs(parent As Control, d As SortedDictionary(Of String, String))
        For Each c As Control In parent.Controls
            If TypeOf c Is NumericUpDown Then
                d(c.Name) = DirectCast(c, NumericUpDown).Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
            ElseIf TypeOf c Is ComboBox Then
                Dim cb = DirectCast(c, ComboBox)
                If cb.SelectedItem IsNot Nothing Then d(c.Name) = cb.SelectedItem.ToString
            End If
            If c.HasChildren Then CollectInputs(c, d)
        Next
    End Sub

    Private Sub ApplyInputs(parent As Control, d As Dictionary(Of String, String), combosPass As Boolean)
        For Each c As Control In parent.Controls
            Dim v As String = Nothing
            If d.TryGetValue(c.Name, v) Then ApplyInputValue(c, v, combosPass)
            If c.HasChildren Then ApplyInputs(c, d, combosPass)
        Next
    End Sub

    'combosPass = True restores ComboBox units, False restores NumericUpDown values
    Private Shared Sub ApplyInputValue(c As Control, v As String, combosPass As Boolean)
        If combosPass Then
            If TypeOf c Is ComboBox Then SelectComboItem(DirectCast(c, ComboBox), v)
        ElseIf TypeOf c Is NumericUpDown Then
            SetNumericValue(DirectCast(c, NumericUpDown), v)
        End If
    End Sub

    Private Shared Sub SelectComboItem(cb As ComboBox, text As String)
        Dim idx = cb.Items.IndexOf(text)
        If idx >= 0 Then cb.SelectedIndex = idx
    End Sub

    Private Shared Sub SetNumericValue(nud As NumericUpDown, text As String)
        Dim x As Decimal
        If Decimal.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, x) Then
            nud.Value = Math.Max(nud.Minimum, Math.Min(nud.Maximum, x))
        End If
    End Sub

    Private Shared Function SafeFileName(s As String) As String
        For Each ch In Path.GetInvalidFileNameChars()
            s = s.Replace(ch, "_"c)
        Next
        Return s.Trim()
    End Function

    '---- tiny dependency-free JSON helpers (flat object, string values only) ----
    Private Shared Function JsonPair(key As String, value As String) As String
        Return "  """ & JsonEscape(key) & """: """ & JsonEscape(value) & """"
    End Function

    Private Shared Function JsonEscape(s As String) As String
        Dim sb As New StringBuilder
        For Each ch In s
            Select Case ch
                Case """"c
                    sb.Append("\""")
                Case "\"c
                    sb.Append("\\")
                Case ControlChars.Lf
                    sb.Append("\n")
                Case ControlChars.Cr
                    sb.Append("\r")
                Case ControlChars.Tab
                    sb.Append("\t")
                Case Else
                    If AscW(ch) < 32 Then
                        sb.Append("\u" & AscW(ch).ToString("x4"))
                    Else
                        sb.Append(ch)
                    End If
            End Select
        Next
        Return sb.ToString
    End Function

    Private Shared Function ParseFlatJson(text As String) As Dictionary(Of String, String)
        'collects all quoted strings in order: key, value, key, value ...
        Dim tokens As New List(Of String)
        Dim i As Integer = 0
        While i < text.Length
            If text(i) = """"c Then
                i += 1
                tokens.Add(ReadJsonString(text, i))
            End If
            i += 1
        End While

        Dim d As New Dictionary(Of String, String)
        For k As Integer = 0 To tokens.Count - 2 Step 2
            d(tokens(k)) = tokens(k + 1)
        Next
        Return d
    End Function

    'Reads one string body; i starts just after the opening quote and ends on the closing quote
    Private Shared Function ReadJsonString(text As String, ByRef i As Integer) As String
        Dim sb As New StringBuilder
        While i < text.Length AndAlso text(i) <> """"c
            If text(i) = "\"c AndAlso i + 1 < text.Length Then
                i += 1
                AppendEscaped(text, i, sb)
            Else
                sb.Append(text(i))
            End If
            i += 1
        End While
        Return sb.ToString
    End Function

    'Decodes the escape character at text(i) (the character after the backslash); i ends on its last character
    Private Shared Sub AppendEscaped(text As String, ByRef i As Integer, sb As StringBuilder)
        Select Case text(i)
            Case "n"c
                sb.Append(ControlChars.Lf)
            Case "r"c
                sb.Append(ControlChars.Cr)
            Case "t"c
                sb.Append(ControlChars.Tab)
            Case "u"c
                If i + 4 < text.Length Then
                    sb.Append(ChrW(Convert.ToInt32(text.Substring(i + 1, 4), 16)))
                    i += 4
                End If
            Case Else
                sb.Append(text(i))
        End Select
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        'Trafo 1:1
        NumericUpDown28.Value = 400     '[uH]
        NumericUpDown45.Value = 400     '[uH]

        CalcTransducer()
    End Sub
    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        'Trafo 1:1.5
        NumericUpDown28.Value = 400     '[uH]
        NumericUpDown45.Value = 2.25 * 400     '[uH]
        CalcTransducer()
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        'Trafo 1:2
        NumericUpDown28.Value = 400     '[uH]
        NumericUpDown45.Value = 4 * 400     '[uH]
        CalcTransducer()
    End Sub
End Class
