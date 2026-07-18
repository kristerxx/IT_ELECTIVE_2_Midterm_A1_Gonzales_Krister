namespace IT_ELECTIVE_2_Midterm_A1_Gonzales_Krister.Models

open System

type ErrorViewModel =
    { RequestId: string }

    member this.ShowRequestId =
        not (String.IsNullOrEmpty(this.RequestId))
