import json
filename = "../data/output.json"
def writeOutput(data):
    
    with open(filename, 'w') as f:
        json.dump(data, f, indent=4)
