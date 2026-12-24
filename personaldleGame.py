from tkinter import *

# Setting up the window
root = Tk()
root.title("Idle Business Game")
root.geometry("600x500")  # Slightly larger window for more space

# Setting up the currency
gold = 0
goldRate = 0
clickRate = 10
upgradeCost = 10
upgradeFactor = 1.5

# Widget storage for better organization
widgets = {
    "labels": {
        "title": Label(root, text="Idle Business Game", font=("Helvetica", 18, "bold")),
        "gold": Label(root, text=f"Gold: {gold}", font=("Helvetica", 14)),
        "goldRate": Label(root, text=f"Gold rate: {goldRate}", font=("Helvetica", 14)),
    },
    "buttons": {
        "earn": Button(root, text="💰 Earn", command=lambda: add_money(), font=("Helvetica", 12), bg="#4CAF50", fg="white", relief=RAISED),
    }
}
Businesses = {
    "Business 1": {
        "cost": 100,
        "goldRate": 5,
        "label": Label(root, text="Business 1: Cost 100 | Gold Rate +5", font=("Helvetica", 12)),
        "button": Button(root, text="Upgrade Business 1", command=lambda: upgrade_business(1), font=("Helvetica", 12), bg="#2196F3", fg="white", relief=RAISED)
    },
    "Business 2": {
        "cost": 200,
        "goldRate": 10,
        "label": Label(root, text="Business 2: Cost 200 | Gold Rate +10", font=("Helvetica", 12)),
        "button": Button(root, text="Upgrade Business 2", command=lambda: upgrade_business(2), font=("Helvetica", 12), bg="#2196F3", fg="white", relief=RAISED)
    },
    "Business 3": {
        "cost": 300,
        "goldRate": 15,
        "label": Label(root, text="Business 3: Cost 300 | Gold Rate +15", font=("Helvetica", 12)),
        "button": Button(root, text="Upgrade Business 3", command=lambda: upgrade_business(3), font=("Helvetica", 12), bg="#2196F3", fg="white", relief=RAISED)
    },
    "Business 4": {
        "cost": 400,
        "goldRate": 20,
        "label": Label(root, text="Business 4: Cost 400 | Gold Rate +20", font=("Helvetica", 12)),
        "button": Button(root, text="Upgrade Business 4", command=lambda: upgrade_business(4), font=("Helvetica", 12), bg="#2196F3", fg="white", relief=RAISED)
    },
    "Business 5": {
        "cost": 500,
        "goldRate": 50,
        "label": Label(root, text="Business 5: Cost 500 | Gold Rate +50", font=("Helvetica", 12)),
        "button": Button(root, text="Upgrade Business 5", command=lambda: upgrade_business(5), font=("Helvetica", 12), bg="#2196F3", fg="white", relief=RAISED)
    }
}

# Adding game logic
def add_money():
    global gold
    gold += clickRate
    widgets["labels"]["gold"].config(text=f"Gold: {gold}")

def upgrade_business(business_id):
    global gold, goldRate
    business = Businesses[f"Business {business_id}"]
    if gold >= business["cost"]:
        gold -= business["cost"]
        goldRate += business["goldRate"]
        widgets["labels"]["goldRate"].config(text=f"Gold rate: {goldRate}")
        business["cost"] = int(business["cost"] * upgradeFactor)
        # Update the labels
        business["label"].config(text=f"Business {business_id}: Cost {business['cost']} | Gold Rate +{business['goldRate']}")
        business["button"].config(text=f"Upgrade Business {business_id} ({business['goldRate']} goldRate)")

# Passive income trigger
def passive_income():
    global gold
    gold += goldRate
    widgets["labels"]["gold"].config(text=f"Gold: {gold}")
    root.after(1000, passive_income)

root.after(1000, passive_income)

# Pack widgets using a loop
for label in widgets["labels"].values():
    label.pack(pady=10)

for button in widgets["buttons"].values():
    button.pack(pady=10)

for business in Businesses.values():
    business["label"].pack(pady=10)
    business["button"].pack(pady=10)

# Showing the window
root.mainloop()
