
from pathlib import Path
import pandas as pd

# Project paths
BASE_DIR = Path(__file__).resolve().parent.parent
RAW_DIR = BASE_DIR / "data" / "raw"
PROCESSED_DIR = BASE_DIR / "data" / "processed"

PROCESSED_DIR.mkdir(parents=True, exist_ok=True)


def main():
    # 1. Load original CDC NHANES files
    demo = pd.read_sas(
        RAW_DIR / "DEMO_J.xpt", format="xport"
    )

    bmx = pd.read_sas(
        RAW_DIR / "BMX_J.xpt", format="xport"
    )

    diq = pd.read_sas(
        RAW_DIR / "DIQ_J.xpt", format="xport"
    )

    # 2. Select relevant variables
    demo = demo[
        ["SEQN", "RIAGENDR", "RIDAGEYR"]
    ]

    bmx = bmx[
        ["SEQN", "BMXWT", "BMXHT", "BMXBMI"]
    ]

    diq = diq[
        ["SEQN", "DIQ010"]
    ]

    # 3. Combine records by participant ID
    merged = (
        demo.merge(
            bmx,
            on="SEQN",
            how="inner",
            validate="one_to_one",
        )
        .merge(
            diq,
            on="SEQN",
            how="inner",
            validate="one_to_one",
        )
    )

    # 4. Keep adults and clear Yes/No responses
    adult_data = merged[
        (merged["RIDAGEYR"] >= 20)
        & (merged["DIQ010"].isin([1, 2]))
    ].copy()

    # 5. Define experimental binary target
    # 1 = Self-reported previous diabetes diagnosis
    # 0 = No self-reported previous diagnosis
    adult_data["diabetes_target"] = (
        adult_data["DIQ010"] == 1
    ).astype(int)

    # 6. Save dataset without filling missing values.
    # Imputation will be fitted on training data only
    # during model development to avoid data leakage.
    output_file = (
        PROCESSED_DIR / "diabetes_adults.csv"
    )

    adult_data.to_csv(
        output_file,
        index=False
    )

    print("Preprocessing completed!")
    print("Merged records:", len(merged))
    print("Eligible adult records:", len(adult_data))

    print("\nTarget distribution:")
    print(
        adult_data["diabetes_target"]
        .value_counts()
        .sort_index()
    )

    print("\nMissing values:")
    print(adult_data.isnull().sum())

    print("\nSaved dataset:", output_file)


if __name__ == "__main__":
    main()
