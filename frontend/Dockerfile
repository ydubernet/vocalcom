FROM node:24.14.1-slim

WORKDIR /app

# Install dependencies
COPY package*.json ./
# Use `npm ci` when a lockfile exists for reproducible installs,
# otherwise fall back to `npm install` so the Docker build still works.
RUN if [ -f package-lock.json ]; then \
			npm ci --no-audit --no-fund; \
		else \
			npm install --no-audit --no-fund; \
		fi

# Copy source
COPY . .

EXPOSE 5173

# Start dev server listening on all interfaces
CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]
