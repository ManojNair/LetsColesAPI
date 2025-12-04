# Proyecto FastAPI - Hello World

## Descripción

Este es un proyecto simple de FastAPI que devuelve un mensaje "Hello World". Es ideal para comenzar con FastAPI y aprender los conceptos básicos de esta moderna framework web de Python.

## Requisitos

- Python 3.7 o superior
- pip (gestor de paquetes de Python)

## Instalación

1. Clona o descarga este repositorio
2. Instala las dependencias necesarias:

```powershell
pip install -r requirements.txt
```

## Uso

Para ejecutar la aplicación:

```powershell
python app.py
```

El servidor se iniciará en `http://localhost:8000`

## Endpoints

- **GET /** - Devuelve un mensaje de "Hello World"
  - Respuesta: `{"message": "Hello World"}`

## Documentación Interactiva

FastAPI genera automáticamente documentación interactiva de la API:

- **Swagger UI**: http://localhost:8000/docs
- **ReDoc**: http://localhost:8000/redoc

## Estructura del Proyecto

```
LearningGHCopilot/
├── app.py              # Aplicación principal de FastAPI
├── demp.py             # Archivo auxiliar
├── requirements.txt    # Dependencias del proyecto
└── README.md          # Este archivo
```

## Dependencias

- `fastapi==0.104.1` - Framework web moderno y rápido para construir APIs
- `uvicorn==0.24.0` - Servidor ASGI para ejecutar aplicaciones FastAPI

## Características

✨ Simple y fácil de entender  
🚀 Rápido y eficiente  
📚 Documentación automática  
🔧 Fácil de extender y personalizar

## Licencia

Este proyecto es de código abierto y está disponible para uso educativo.
