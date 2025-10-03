'Andrew Stein
'4/7/2022
'This program will compare the gas cost of driving two cars 
Option Strict On
Public Class frm
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim dblMPGcar1 As Double
        Dim dblMPGcar2 As Double
        Dim intnumberofmiles As Integer
        Dim intnumberofyears As Integer
        Dim deccostofgas As Decimal
        Dim dblMilesperDollar1 As Double
        Dim dblMilesperDollar2 As Double
        Dim decDollarsperYear1 As Decimal
        Dim decDollarsperYear2 As Decimal
        Dim decCar1Total As Decimal
        Dim decCar2Total As Decimal
        Dim deccostdifferance As Decimal
        Dim strMPGcar1 As String
        Dim strcostofgas As String
        Dim strMPGcar2 As String
        Dim strnumberofmiles As String
        Dim strnumberofyears As String
        Try
            strMPGcar1 = txtMPG1.Text
            dblMPGcar1 = Convert.ToDouble(strMPGcar1)
            strMPGcar2 = txtMPG2.Text
            dblMPGcar2 = Convert.ToDouble(strMPGcar2)
            strcostofgas = txtGasCost.Text
            deccostofgas = Convert.ToDecimal(strcostofgas)
            strnumberofmiles = txtYearlyMiles.Text
            intnumberofmiles = Convert.ToInt32(strnumberofmiles)
            strnumberofyears = txtYearsofdriving.Text
            intnumberofyears = Convert.ToInt32(strnumberofyears)

            If intnumberofyears >= 1 And intnumberofyears <= 10 Then
                dblMilesperDollar1 = Convert.ToDecimal(deccostofgas * dblMPGcar1)
                dblMilesperDollar2 = Convert.ToDecimal(deccostofgas * dblMPGcar2)

                decDollarsperYear1 = Convert.ToDecimal(intnumberofmiles / dblMilesperDollar1)
                decDollarsperYear2 = Convert.ToDecimal(intnumberofmiles / dblMilesperDollar2)

                decCar1Total = decDollarsperYear1 * intnumberofyears
                decCar2Total = decDollarsperYear2 * intnumberofyears

                If decCar1Total < decCar2Total Then
                    deccostdifferance = decCar2Total - decCar1Total
                    MsgBox("Your car 1 will cost " & deccostdifferance.ToString("C") & " less than car 2 over " & intnumberofyears & " years.")
                Else
                    If decCar2Total < decCar1Total Then
                        deccostdifferance = decCar1Total - decCar2Total
                        MsgBox("Your car 2 will cost " & deccostdifferance.ToString("C") & " less than car 1 over " & intnumberofyears & " years.")
                    Else
                        MsgBox("Both your cars will cost the same")
                    End If
                End If
                MsgBox("Car 1 will cost " & decCar1Total.ToString("C"))
                MsgBox("Car 2 will cost " & decCar2Total.ToString("C"))
            Else
                MsgBox("Please enter valid number of years")
            End If
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a whole number")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
End Class
'MPG1 = 25      MG2 = 15        Gas Cost = 3.15         Miles in a year = 30000     Years going to drive car = 7
'Car 2 will cost $1777.78 more than car 1       car 1 = $2,666.67    car 2 = $4,444.44
'
'MPG1 = 22      MG2 = 13        Gas Cost = 2.65         Miles in a year = 70000     Years going to drive car = 10
'Car 2 will cost $8,312.44 more than car 1       car 1 = $12,006.86    car 2 = $20,319.30