import json
filepath = "../data/data.json"

def readData():
    with open(filepath, 'r') as f:
        data = json.load(f)
    return data
    