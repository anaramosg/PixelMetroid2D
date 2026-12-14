# Diseño del nivel: Ruinas y Cueva (metroidvania 2D)

Este documento recoge el diseño del nivel para implementarlo. Todo el nivel ocurre en **una sola escena** con dos bucles que salen del mismo punto central (Inicio).

## 0. Entorno de trabajo

- **Motor:** Unity, en 2D. Los scripts son en C#.
- **Editor de código:** Visual Studio.
- **Control de versiones:** Git, gestionado con **GitHub Desktop**.

### Instrucciones para Claude Code

- Revisa el proyecto existente antes de crear nada y reutiliza los scripts, prefabs y nombres que ya haya. No inventes mecánicas que no estén en este documento.
- Trabaja **una mecánica cada vez**. Al terminar cada una, explica qué hay que montar en el editor de Unity: qué componentes añadir, qué valores poner en el Inspector y qué capas o tags usar.
- Las escenas y los prefabs los monta el alumno en el editor. Tú céntrate en los scripts C# (carpeta `Assets/Scripts`). No edites archivos `.unity`, `.prefab` ni `.meta` a mano.
- Expón los valores ajustables como `[SerializeField]` (tiempos, velocidades, distancias), para poder ajustarlos desde el Inspector sin tocar código.
- No hagas commits ni push. El alumno revisa los cambios y hace los commits desde GitHub Desktop.
- Comprueba que existe un `.gitignore` adecuado para Unity (que ignore `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/` y `UserSettings/`). Si no existe, propónlo.

---

## 1. Propósito de la escena

**Frase guía:** el jugador entra en unas ruinas sin energía y sale cuando reactiva los dos sistemas que abren la Puerta de salida.

- **Objetivo:** abrir la **Puerta de salida**, situada en el Inicio. Se abre cuando están activados **los dos interruptores** del nivel:
  1. El **Generador**, en la cueva.
  2. El **Interruptor de las ruinas**, en el bucle superior.
- **Qué aprende el jugador:** todas las mecánicas obligatorias, introducidas de una en una y combinadas después (apartado 4).
- **Qué se lleva:** al terminar, el jugador domina el movimiento básico, las plataformas especiales, los enemigos y el uso del power-up de doble salto.
- **Coleccionables:** solo hay un tipo, el **power-up de doble salto temporal** (apartado 6). La **llave** es un objeto de misión, no un coleccionable.

---

## 2. Mapa y recorrido

Cada casilla es una sala o pantalla. `||` es un ascensor.

```
                 BUCLE SUPERIOR (Ruinas)
 ||  [Interruptor] <-- [Puerta (llave)]
 ||                          ^
 ||                    [Power-up doble salto]
 ||                          ^
 ||  [Mirador]           [Ritmo]
 ||      ^                   ^
 ||  [Subida atravesables]   |
 ||      ^                   |
 ||==[INICIO + Puerta de salida] --> [Derrumbes] (sube a Ritmo)
            |
            v                BUCLE INFERIOR (Cueva)
         [Bajada] (un solo sentido)               ||
            v                                     ||
         [Derrumbes sobre púas]        [Tesoro: llave] <== parada media
            v                                     ||
         [Cristales intermitentes] --> [Generador] => parada inferior
                                                  ||
                         Ascensor de mina: parada superior = INICIO
```

### Orden de juego previsto

1. **Inicio.** El jugador ve la Puerta de salida apagada, con dos luces que indican los dos sistemas. Desde aquí puede ir a la Subida, al bucle superior o a la cueva.
2. **Subida de atravesables (tutorial seguro).** Sube desde el Inicio hasta el **Mirador**, un saliente sin salida con una reja. Desde el Mirador se ve el ascensor roto y la sala del Interruptor, pero no se puede llegar. Es el «cebo»: el jugador sabe que ahí hay algo.
3. **Cueva (bucle inferior), la que se completa primero:**
   - **Bajada:** caída de un solo sentido por salientes y plataformas atravesables. Las plataformas están demasiado separadas para volver a subir, así que el jugador tiene que completar el bucle.
   - **Derrumbes sobre púas:** las plataformas que se derrumban están encima de un foso de púas que mata al instante.
   - **Cristales intermitentes:** las plataformas intermitentes son cristales que brillan y se apagan. Aquí está la emboscada del pulpo.
   - **Generador:** el jugador activa el interruptor. Se encienden las luces de la cueva, se activa el ascensor de mina y se enciende la primera luz de la Puerta de salida.
   - **Ascensor de mina con tres paradas:** abajo (Generador), en medio (Tesoro) y arriba (Inicio).
   - **Tesoro (parada media):** sala a la que solo se llega en ascensor. Contiene **la llave**.
4. **Bucle superior (Ruinas):**
   - **Derrumbes:** introducción suave a las plataformas que se derrumban, sin púas debajo.
   - **Ritmo:** plataformas intermitentes con un patrón lento. Al final se combinan con derrumbables.
   - **Sala del power-up:** se coge el doble salto temporal y hay que subir hasta la Puerta antes de que se acabe el tiempo.
   - **Puerta con llave:** se abre con la llave de la cueva.
   - **Interruptor de las ruinas:** el jugador arregla el interruptor. El ascensor de las ruinas baja hasta el Inicio (atajo) y se enciende la segunda luz de la Puerta de salida.
5. **Inicio:** con las dos luces encendidas, la Puerta de salida se abre y termina la escena.

### Si el jugador va primero al bucle superior

Llega a la Puerta cerrada sin llave, entiende que le falta algo y vuelve por el mismo camino. Por eso **las plataformas derrumbables tienen que regenerarse** y el camino de vuelta no puede bloquearse. Es intencionado: el jugador ve la cerradura antes que la llave.

### ¿A dónde llevan las plataformas atravesables?

- **Subida del Inicio:** llevan al Mirador (el cebo). Ahí se enseña la mecánica sin peligro.
- **Bajada de la cueva:** se usan en el descenso; separadas para que no se pueda volver a subir.
- **Sala de Ritmo:** se mezclan con intermitentes para dar varias alturas.

---

## 3. Enemigos

El profesor pide que cada enemigo tenga al menos una de estas mecánicas: detectar bordes y paredes, detenerse durante la patrulla, morir al saltarle encima o preparar una emboscada.

### Cangrejo (patrullero)

| Mecánica | Comportamiento |
|---|---|
| Detectar bordes y paredes | Camina de lado. Al chocar con una pared o detectar que no hay suelo delante, cambia de dirección. Nunca se cae de una plataforma. |
| Detenerse durante la patrulla | Cada cierto tiempo se para, mira a un lado y al otro y sigue caminando. |
| Derrotarlo saltando encima | Si el jugador cae sobre él, muere y el jugador rebota. El contacto lateral hace daño al jugador. |

**Dónde aparece:**
- Pasillo entre el Inicio y los Derrumbes del bucle superior: suelo plano, para aprender a saltarle encima sin riesgo.
- Sala del Tesoro: un cangrejo vigila la llave en una plataforma corta, lo que obliga a usar la detección de bordes.
- Ruinas, antes de la sala del power-up: un cangrejo cuya pausa hay que aprovechar para pasar.

### Pulpo (emboscada)

| Mecánica | Comportamiento |
|---|---|
| Preparar una emboscada | Está escondido e inmóvil (en el techo o en un charco de la cueva). Cuando el jugador entra en una zona de activación, sale y ataca: cae del techo o salta hacia el jugador. |
| Derrotarlo saltando encima | Una vez fuera, se le puede matar saltándole encima, igual que al cangrejo. |

**Dónde aparece:** en la sala de Cristales intermitentes de la cueva. La zona de activación está justo antes de una plataforma segura, nunca en mitad de un salto difícil. Antes de que salga hay que avisar con alguna pista visual (burbujas o un tentáculo que asoma).

---

## 4. Mecánicas, obstáculos y aprendizaje

Cada mecánica sigue el mismo patrón: **se presenta sin peligro, después se pone a prueba y al final se combina con otra.**

| Mecánica | Dónde se aprende | Dónde se pone a prueba | Efecto en el recorrido |
|---|---|---|---|
| Plataformas atravesables | Subida del Inicio | Bajada de la cueva, Ritmo | Dan acceso vertical. En la cueva crean un camino de un solo sentido |
| Plataformas derrumbables | Derrumbes de las ruinas (sin púas) | Derrumbes de la cueva (sobre púas) | Obligan a no quedarse quieto. Se regeneran para permitir volver atrás |
| Plataformas intermitentes | Ritmo (patrón lento) | Cristales de la cueva, con el pulpo | Marcan el ritmo: el jugador tiene que esperar y observar |
| Llave y puerta | Puerta de las ruinas | — | Bloquea el bucle superior hasta completar la cueva |
| Doble salto temporal (power-up) | Sala del power-up | Subida hasta la Puerta con tiempo límite | Reto contrarreloj. Avisar cuando se esté acabando |
| Ascensor con paradas e interruptor | Generador y ascensor de mina | Interruptor de las ruinas | Abren atajos de vuelta al Inicio y cierran los bucles |

---

## 5. Peligros

| Peligro | Efecto | Dónde |
|---|---|---|
| Trampas de púas | Hacen daño y empujan al jugador hacia atrás | Pasillos de las ruinas y de la cueva |
| Foso de púas bajo los derrumbes | Muerte instantánea; reaparece en el último punto de control | Derrumbes de la cueva |
| Contacto lateral con enemigos | Hace daño | Donde haya cangrejos o pulpos |
| Fin del doble salto | Si se acaba en el aire, el jugador cae | Subida hasta la Puerta |

**Puntos de control (reaparición):** Inicio, Generador y sala del power-up. Así una muerte en las púas no obliga a repetir media cueva.

---

## 6. Coleccionables

- **Power-up de doble salto temporal:** al cogerlo, el jugador puede hacer doble salto durante X segundos (ajustar probando, unos 8–10 s para empezar). Tiene que verse un aviso visual o sonoro cuando quedan pocos segundos. El objeto **reaparece** al poco de cogerlo, para poder reintentar.
- **Llave (objeto de misión):** está en el Tesoro y abre la Puerta de las ruinas. Debe verse en la interfaz mientras el jugador la lleve.

No hay más coleccionables en este nivel.

---

## 7. Especificaciones técnicas de las mecánicas

Pistas de implementación en Unity 2D: `Rigidbody2D` y `Collider2D` para la física, `Physics2D.Raycast` para detectar suelo y paredes, `OnTriggerEnter2D` para las zonas de activación y corrutinas para los retrasos y temporizadores.

- **Atravesables:** colisión de un solo sentido (se atraviesan desde abajo y se aterriza encima). Usar `PlatformEffector2D` con *Use One Way* activado. Opcional: bajar a través de ellas con abajo + salto.
- **Intermitentes:** ciclo configurable (tiempo visible, tiempo oculto y desfase), para poder hacer patrones. Avisan con un parpadeo antes de desaparecer. Si desaparecen con el jugador encima, el jugador cae.
- **Derrumbables:** al pisarlas, avisan (temblor o cambio de color), caen tras un retraso configurable y se regeneran tras otro tiempo configurable.
- **Ascensores:** lista de paradas. Cada uno empieza desactivado hasta que se activa su interruptor. Una vez activo, espera en cada parada a que el jugador lo llame o lo active, y tiene que poder llamarse desde cualquier parada.
- **Interruptores:** cada interruptor activa su ascensor y enciende una luz de la Puerta de salida. Cuando los dos están activos, la Puerta de salida se abre.
- **Puerta con llave:** se abre si el jugador tiene la llave y la llave se consume.
- **Enemigos:** usar detección de suelo y pared delante del enemigo (por ejemplo, con raycasts). La zona de activación del pulpo es un trigger. Para saber si el jugador ha caído encima, comprobar que viene de arriba y está cayendo; si es así, el enemigo muere y el jugador rebota.

---

## 8. Lista de comprobación

- [ ] Se puede completar el nivel en orden cueva → ruinas.
- [ ] Si el jugador va primero a las ruinas, puede volver al Inicio sin quedarse atascado.
- [ ] Todas las plataformas derrumbables se regeneran.
- [ ] Los dos ascensores funcionan solo después de activar su interruptor y se pueden llamar desde todas sus paradas.
- [ ] El cangrejo cambia de dirección en paredes y bordes, se detiene durante la patrulla y muere al saltarle encima.
- [ ] El pulpo se activa al entrar en su zona y muere al saltarle encima.
- [ ] Las púas del foso de la cueva matan al instante y el jugador reaparece en el último punto de control.
- [ ] El doble salto temporal avisa antes de acabarse y el objeto reaparece.
- [ ] La Puerta de salida se abre solo cuando los dos interruptores están activos.
