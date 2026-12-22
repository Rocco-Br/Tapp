# Raspberry Pi hosting

Every push to `main` that passes CI publishes `ghcr.io/rocco-br/tapp-api` and `ghcr.io/rocco-br/tapp-web` for amd64 and arm64. A systemd timer on the Pi pulls the repository and these images every 5 minutes and restarts what changed. The Pi needs no open ports and GitHub needs no access to the Pi.

## One-time setup

1. Flash **Raspberry Pi OS Lite (64-bit)** with Raspberry Pi Imager. In its settings set the hostname to `tapp`, a user, Wi-Fi if needed, and enable SSH. The 32-bit OS cannot run the images.
2. SSH in and install Docker and git:

   ```bash
   curl -fsSL https://get.docker.com | sudo sh
   sudo apt install -y git
   ```

3. Clone the repository and create the settings file:

   ```bash
   sudo git clone https://github.com/Rocco-Br/Tapp.git /opt/tapp
   sudo nano /opt/tapp/.env
   ```

   ```ini
   ADMIN_PASSWORD=choose-a-strong-password
   POSTGRES_PASSWORD=choose-another-one
   ORIGIN=http://tapp.local:8080
   ```

   `ORIGIN` is the address people type in the browser. Postgres only reads `POSTGRES_PASSWORD` the first time it creates the database.

4. After the first CI run on `main`, make both images public, so the Pi can pull them without logging in: on GitHub open your profile, **Packages**, `tapp-api`, **Package settings**, **Change visibility**, **Public**. Repeat for `tapp-web`.
5. Install the timer and run it once:

   ```bash
   sudo cp /opt/tapp/deploy/pi/tapp-update.* /etc/systemd/system/
   sudo systemctl daemon-reload
   sudo systemctl enable --now tapp-update.timer
   sudo systemctl start tapp-update.service
   ```

The app runs at http://tapp.local:8080.

## Day to day

- See what the last updates did: `journalctl -u tapp-update`
- Container logs: `cd /opt/tapp && sudo docker compose logs -f`
- The timer also starts stopped containers, so after a reboot or a crash the app is back within a few minutes.

## Moving to Azure later

The images are already built for amd64 and published to a registry, so Azure Container Apps or App Service can run them as they are. Replace this timer with a deploy step at the end of the `publish` job in `.github/workflows/ci.yml`, and use Azure Database for PostgreSQL instead of the `db` container.
