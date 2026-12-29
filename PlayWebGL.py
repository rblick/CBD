from pathlib import Path
import http.server, os, webbrowser
root=Path(__file__).resolve().parent/'Builds'/'WebGL'
if not (root/'index.html').is_file():
    input("Build Astral Observatory WebGL in Unity first. Press Enter to exit.")
else:
    os.chdir(root)
    class Handler(http.server.SimpleHTTPRequestHandler):
        extensions_map={**http.server.SimpleHTTPRequestHandler.extensions_map,'.wasm':'application/wasm','.unityweb':'application/octet-stream'}
    with http.server.ThreadingHTTPServer(('127.0.0.1',0),Handler) as server:
        url='http://127.0.0.1:%d/' % server.server_port
        print(url,'  Close this window to stop the server.',flush=True)
        webbrowser.open(url)
        server.serve_forever()
