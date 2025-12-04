# Copilot Instructions for LearningGHCopilot

## Project Overview
This is a Python FastAPI learning project with a simple "Hello World" API. The project serves as an educational foundation for understanding FastAPI basics.

## Architecture
- **Entry Point**: `app.py` - Main FastAPI application with a single root endpoint
- **Auxiliary Code**: `demp.py` - Contains utility functions (currently shape guessing logic)
- **Server**: Uvicorn ASGI server embedded in `app.py` for local development

## Key Patterns

### FastAPI Application Structure
```python
# Standard pattern used in app.py
from fastapi import FastAPI
app = FastAPI()

@app.get("/")
def read_root():
    return {"message": "Hello World"}
```

### Running the Application
- **Primary method**: `python app.py` (runs uvicorn on port 8000)
- Server binds to `0.0.0.0:8000` for accessibility
- Auto-generated docs available at `/docs` and `/redoc`

## Development Workflow

### Dependencies
- Managed via `requirements.txt` with pinned versions
- Install: `pip install -r requirements.txt`
- Core stack: FastAPI 0.104.1, Uvicorn 0.24.0

### Testing the API
- Run server: `python app.py`
- Access endpoint: `http://localhost:8000/`
- Expected response: `{"message": "Hello World"}`
- Interactive docs: `http://localhost:8000/docs`

## Project Conventions

### Language
- Documentation (README.md) is written in **Spanish** - maintain this when updating docs
- Code comments and variable names use English

### Prompt Engineering
- Custom prompts stored in `.github/prompts/*.prompt.md`
- Use frontmatter format with `agent: agent` header
- See `create-readme.prompt.md` as reference template

## File Purpose Reference
- `app.py` - FastAPI application (production code)
- `demp.py` - Development/demo utilities (not part of main app)
- `requirements.txt` - Python dependencies with pinned versions
- `README.md` - Spanish language project documentation

## When Adding Features
- New endpoints go in `app.py` using FastAPI decorators
- Follow the existing pattern: simple function-based views
- Return JSON-serializable dictionaries
- Utility functions belong in separate files like `demp.py`
