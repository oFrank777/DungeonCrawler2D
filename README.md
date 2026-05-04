# 🗡️ Dungeon Crawler 2D: Exploración y Supervivencia

Un videojuego 2D desarrollado en **Unity** que fusiona la exploración de laberintos guiada por puzzles con la acción trepidante de un *dungeon crawler* procedimental.

## 📖 Descripción del Proyecto

El juego está estructurado en dos fases principales que ofrecen experiencias complementarias:

1. **Nivel 0 (Introducción y Puzzles):** Una experiencia de exploración dentro de un laberinto diseñado a mano. El jugador controla una figura geométrica y debe avanzar en condiciones de visibilidad limitada (mecánica de oscuridad). El objetivo es encontrar objetos que le permitan cambiar de forma para atravesar puertas específicas y evitar a los enemigos explosivos.
2. **Nivel 1 (Supervivencia Procedimental):** Al superar el laberinto, el jugador desciende a las profundidades de la mazmorra. Este nivel se genera proceduralmente mediante algoritmos de "Caminata Aleatoria" (*Random Walk*), garantizando que ninguna partida sea igual a la anterior. Aquí, el enfoque cambia hacia el combate activo con proyectiles, gestión de salud y enfrentamientos contra múltiples tipos de enemigos.

## ✨ Características Principales

- **🎮 Físicas y Movimiento Fluido:** Sistema de movimiento 2D omnidireccional con habilidad de *Dash* (esquiva rápida) gobernado por `Rigidbody2D`.
- **🧩 Sistema de Puzzles por Formas:** Progresión tipo *metroidvania* donde la recolección de ítems cambia la forma del jugador para acceder a nuevas áreas.
- **🗺️ Generación Procedimental:** Creación dinámica de habitaciones, pasillos y obstáculos para una alta rejugabilidad.
- **🔦 Iluminación Dinámica y Atmósfera:** Uso de **Universal Render Pipeline (URP)** para crear efectos de luces 2D, viñetas oscuras y un sistema de visibilidad reducida (Linterna) que fomenta la tensión y la exploración.
- **👾 Inteligencia Artificial:** Diferentes arquetipos de enemigos:
  - *Exploders:* Detectan la proximidad y detonan.
  - *Chasers:* Persiguen implacablemente al jugador.
  - *Shooters:* Mantienen la distancia y atacan con proyectiles.
- **❤️ Sistema de Salud Universal:** HUD integrado para el jugador, invulnerabilidad temporal al recibir daño y efectos visuales de impacto (*Damage Flash* y *Damage Numbers*).

## 🛠️ Tecnologías y Herramientas

- **Motor Gráfico:** Unity 2022.3 LTS
- **Lenguaje:** C#
- **Renderizado:** Universal Render Pipeline (URP 2D)
- **Diseño de Niveles:** Tilemap System (Unity 2D)
- **Físicas:** Unity Physics 2D

## 🕹️ Controles

| Acción | Tecla / Input |
| :--- | :--- |
| **Moverse** | `W` `A` `S` `D` o `Flechas` |
| **Dash (Esquivar)** | `Barra Espaciadora` |
| **Apuntar** | `Ratón` (Mouse) |
| **Disparar** | `Clic Izquierdo` |
| **Pausa** | `ESC` |

## 🚀 Instalación y Configuración

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/tu-usuario/dungeon-crawler-2d.git
   ```
2. **Abrir en Unity:**
   Abre el proyecto usando **Unity Hub**. Es estrictamente necesario utilizar **Unity 2022.3.x LTS** para garantizar la compatibilidad de los scripts.
3. **Configuración de URP (Si los gráficos se ven morados):**
   - Ve a `Window > Package Manager` y asegúrate de que **Universal RP** esté instalado.
   - Ve a `Edit > Project Settings > Graphics`.
   - Asegúrate de que el archivo `UniversalRenderPipelineAsset` (o similar configurado con *2D Renderer*) esté asignado en la ranura *Scriptable Render Pipeline Settings*.
4. **Jugar:**
   Abre la escena `MainMenuScene` ubicada en la carpeta `Assets/Scenes` y presiona **Play**.

## 📂 Estructura del Código
El proyecto sigue principios de código limpio y separación de responsabilidades. Todos los scripts carecen de comentarios innecesarios y están estructurados en carpetas semánticas dentro de `Assets/Scripts`:
- `Player/`: Controladores de movimiento y salud.
- `Enemies/`: Lógica de IA y ataques.
- `Dungeon/`: Generación procedimental y puertas.
- `Lighting/`: Gestión de URP y Niebla de guerra.
- `Managers/`: Gestión de flujo de juego y UI.

## 📜 Licencia
Este proyecto fue desarrollado con fines académicos y de laboratorio para la demostración de mecánicas 2D. Todos los scripts originales son de libre uso educativo.
