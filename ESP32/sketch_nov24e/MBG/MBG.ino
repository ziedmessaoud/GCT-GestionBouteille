#include <WiFi.h>
#include <HardwareSerial.h>

HardwareSerial SerialTerminal(2);  // Utilisez les broches RX16 et TX17 de l'ESP32
const char* ssid = "HakimTechnologies"; //login
const char* password = "hakim2023";//mot de passe 
WiFiServer server(1470);
#define RX1 16
#define TX1 17
bool isClientConnected = false;

void setup() {
  Serial.begin(4800); 
  SerialTerminal.begin(4800, SERIAL_8N1, RX1, TX1); // Configuration de l'UART ""LIAISON SERIE (TX / RX )""

  WiFi.softAPdisconnect(true);
  IPAddress ip(172, 56, 211, 47);  // Remplacez ces valeurs par l'adresse IP statique souhaitée
  IPAddress gateway(172, 56 , 211, 202);
  IPAddress subnet(255, 255, 255, 0);
  WiFi.config(ip, gateway, subnet);

  WiFi.begin(ssid, password);
  while (WiFi.status() != WL_CONNECTED) {
    delay(1000);
    Serial.println("Connexion au WiFi...");
  }

  server.begin();
  Serial.println("WiFi démarré");
}
void loop() {
  WiFiClient client = server.available();  // Corrected typo: WiFiClinet to WiFiClient
  
  if (client) {
    isClientConnected = true;

    while (client.connected()) {
      // Transmettre les données du terminal au client Wi-Fi
      while (SerialTerminal.available()) {
        uint8_t dataFromTerminal = SerialTerminal.read();
        client.write(dataFromTerminal);
      }

      // Transmettre les données du client Wi-Fi au terminal
      while (client.available()) {
        uint8_t dataFromClient = client.read();
        SerialTerminal.write(dataFromClient);
      }

      // Ajouter une petite pause pour éviter un traitement trop rapide
      delay(10);
    }

    client.stop();
    isClientConnected = false;
  }
}