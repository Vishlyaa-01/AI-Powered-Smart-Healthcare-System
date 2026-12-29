
from pathlib import Path
import pandas as pd

BASE_DIR = Path(__file__).resolve().parent.parent

PROCESSED_DIR = BASE_DIR / "data" / "processed"

DIABETES_FILE = PROCESSED_DIR / "diabetes_adults.csv"

BP_FILE = PROCESSED_DIR / "blood_pressure_features.csv"

OUTPUT_FILE = PROCESSED_DIR / "diabetes_with_bp.csv"


def main():
    diabetes = pd.read_csv(DIABETES_FILE)
    bp = pd.read_csv(BP_FILE)

    # Keep every eligible adult, including those
    # without blood pressure measurements.
    merged = diabetes.merge(
        bp,
        on="SEQN",
        how="left",
        validate="one_to_one"
    )

    print("Original diabetes dataset:", diabetes.shape)
    print("Blood pressure dataset:", bp.shape)
    print("Expanded dataset:", merged.shape)

    assert len(merged) == len(diabetes), (
        "Participant count changed unexpectedly."
    )

    print("\nMissing blood pressure values:")
    print(
        merged[
            ["avg_systolic_bp", "avg_diastolic_bp"]
        ].isnull().sum()
    )

    print("\nTarget distribution:")
    print(merged["diabetes_target"].value_counts())

    merged.to_csv(OUTPUT_FILE, index=False)

    print("\nExpanded dataset saved:")
    print(OUTPUT_FILE)


if __name__ == "__main__":
    main()
