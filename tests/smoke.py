import json
from urllib.request import urlopen

def get(route):
    with urlopen("http://localhost:5202" + route, timeout=5) as response:
        return json.load(response)

assert get("/health/live")["status"] == "live"
assert get("/api/v1/demo")["results"] == ['One kit available', 'Two kits exceed stock']
print("AutoSphere smoke checks passed")
