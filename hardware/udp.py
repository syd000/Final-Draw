import sys 
import socket
import serial

def main(): 
    # read the data from the serial terminal and read the second piece of data
    if len(sys.argv < 2): 
        print("Usage: python serial_to_udp.py (COMX) [baud]")
        sys.exit(1)
    
    port = sys.argv[1]
    baud = int(sys.argv[2]) if len(sys.argv) >= 3 else 115200

    ser = serial.Serial(port, baud, timeout = 1)
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

    addr = ("127.0.0.1", 9000)
    print(f"Reading {port} @ {baud}, forwarding UDP to {addr}")

    while True: 
        line = ser.readline()
        if not line: 
            continue
        try: 
            msg = line.decode("utf-8", errors="ignore").strip()
        except Exception:
            continue
        if msg:
            sock.sento(msg.encode("utf-8"), addr)

if __name__ == "__main__":
    main()