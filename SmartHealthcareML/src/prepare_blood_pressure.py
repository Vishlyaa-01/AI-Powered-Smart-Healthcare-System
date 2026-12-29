
from pathlib import Path

import pandas as pd

BASE_DIR = Path(__file__).resolve().parent.parent

RAW_FILE = BASE_DIR / "data" / "raw" / "BPX_J.xpt"

OUTPUT_FILE = (
    BASE_DIR / "data" / "processed" /
    "blood_pressure_features.csv"
)


def main():
    # Load official CDC NHANES data
    bp = pd.read_sas(RAW_FILE, format="xport")

    systolic_columns = [
        "BPXSY1",
        "BPXSY2",
        "BPXSY3"
    ]

    diastolic_columns = [
        "BPXDI1",
        "BPXDI2",
        "BPXDI3"
    ]

    # Work on a copy to preserve raw values.
    bp_data = bp[
        ["SEQN"] +
        systolic_columns +
        diastolic_columns
    ].copy()


    # Exclude zero and near-zero diastolic readings
    # from the experimental average calculation.
    # SAS XPORT zero values can appear as tiny
    # positive floating-point numbers.
    bp_data[diastolic_columns] = (
        bp_data[diastolic_columns]
        .mask(bp_data[diastolic_columns] < 1)
    )


    # Calculate the mean of available readings.
    # If all readings are missing, the result is NaN.
    bp_data["avg_systolic_bp"] = (
        bp_data[systolic_columns].mean(axis=1)
    )

    bp_data["avg_diastolic_bp"] = (
        bp_data[diastolic_columns].mean(axis=1)
    )

    # Retain only identifier and engineered features.
    result = bp_data[
        [
            "SEQN",
            "avg_systolic_bp",
            "avg_diastolic_bp"
        ]
    ].copy()

    OUTPUT_FILE.parent.mkdir(
        parents=True, exist_ok=True
    )

    result.to_csv(OUTPUT_FILE, index=False)

    print("Blood pressure feature engineering complete!")
    print("Output shape:", result.shape)

    print("\nMissing engineered values:")
    print(result.isnull().sum())

    print("\nFeature statistics:")
    print(
        result[
            ["avg_systolic_bp", "avg_diastolic_bp"]
        ].describe().round(2)
    )

    print("\nSaved:", OUTPUT_FILE)


if __name__ == "__main__":
    main()
