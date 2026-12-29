
from pathlib import Path

import pandas as pd
import matplotlib.pyplot as plt

BASE_DIR = Path(__file__).resolve().parent.parent

DATA_FILE = (
    BASE_DIR / "data" / "processed" / "diabetes_adults.csv"
)

OUTPUT_DIR = BASE_DIR / "data" / "processed"
OUTPUT_DIR.mkdir(parents=True, exist_ok=True)


def main():
    df = pd.read_csv(DATA_FILE)

    # Compare BMI distributions between two groups.
    no_diabetes = df.loc[
        df["diabetes_target"] == 0, "BMXBMI"
    ].dropna()

    reported_diabetes = df.loc[
        df["diabetes_target"] == 1, "BMXBMI"
    ].dropna()

    plt.figure(figsize=(9, 5))

    plt.hist(
        no_diabetes,
        bins=30,
        alpha=0.6,
        density=True,
        label="No reported diagnosis"
    )

    plt.hist(
        reported_diabetes,
        bins=30,
        alpha=0.6,
        density=True,
        label="Reported diagnosis"
    )

    plt.xlabel("Body Mass Index (BMI)")
    plt.ylabel("Density")
    plt.title(
        "BMI Distribution by Self-Reported Diabetes Status"
    )
    plt.legend()
    plt.tight_layout()

    output_file = OUTPUT_DIR / "bmi_distribution.png"

    plt.savefig(output_file, dpi=150)
    plt.close()

    print("Visualization saved successfully!")
    print("File:", output_file)


if __name__ == "__main__":
    main()
