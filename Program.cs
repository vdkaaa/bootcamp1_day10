using System;
using System.Diagnostics;
using System.Numerics;

class Program
{
    private static float _startValue = 0f;
    private static float _endValue = 100f;
    private static float _duration = 2.0f; // 3 segundos para ir de A a B
    private static Stopwatch _stopwatch = new Stopwatch();


    //Kata5
    // Variables de posición (usamos float para simular coordenadas 2D/3D)
    private static float _playerX = 0f;
    private static float _cameraX = 0f; // La cámara inicia en el mismo lugar que el jugador
    
    // Factor de suavidad (el 't' en Lerp)
    private const float SmoothFactor = 0.05f;
    static void Main(string[] args)
    {
        Console.WriteLine("Kata 1: Lerp escalar");
        Console.WriteLine(Lerp(0, 10, 0.5f)); // 5

        Console.WriteLine("\nKata 2: Lerp Vector2");
        Vector2 A = new Vector2(0, 0);
        Vector2 B = new Vector2(10, 10);
        Console.WriteLine(LerpVector2(A, B, 0.3f));

        Console.WriteLine("\nKata 3: Movimiento suave");
        Vector2 pos = new Vector2(0, 0);
        Vector2 target = new Vector2(10, 0);

        for (int i = 0; i < 10; i++)
        {
            pos = LerpVector2(pos, target, 0.1f);
            Console.WriteLine(pos);
        }

        Console.WriteLine("Kata 4");
        _stopwatch.Start();
        Console.WriteLine($"Iniciando Lerp de {_startValue} a {_endValue} en {_duration} segundos.");

        while (true)
        {
            float currentValue = LerpTime(_startValue, _endValue, _duration);
            Console.WriteLine($"Tiempo: {_stopwatch.Elapsed.TotalSeconds:F2}s | Valor: {currentValue:F2}");

            // Condición de parada: si ya hemos llegado al final
            if (_stopwatch.Elapsed.TotalSeconds >= _duration)
            {
                // Asegurarse de que el valor final sea EXACTAMENTE el valor B
                float finalValue = LerpTime(_startValue, _endValue, _duration);
                Console.WriteLine($"\n¡Finalizado! Valor final: {finalValue:F2}");
                break;
            }

            // Pausa pequeña para simular el tiempo entre "frames"
            Thread.Sleep(100); // Espera 100ms (~10 FPS de simulación)
        }

        #region Kata5
        Console.WriteLine("--- Iniciando Simulación Smooth Follow (Cámara) ---");
        Console.WriteLine($"Factor de Suavidad: {SmoothFactor}\n");

        // Simular 20 frames de movimiento
        for (int frame = 1; frame <= 20; frame++)
        {
            // 1. Mover el Jugador (Simulación de entrada del usuario)
            // Movemos al jugador 1 unidad a la derecha en el frame 5 y 10.
            if (frame == 5)
            {
                _playerX += 10f;
                Console.WriteLine($"\n[FRAME {frame:D2}] 🏃 El JUGADOR se ha movido a: {_playerX:F2}");
            }
            if (frame == 10)
            {
                _playerX += 5f;
                Console.WriteLine($"[FRAME {frame:D2}] 🏃 El JUGADOR se ha movido a: {_playerX:F2}");
            }

            // 2. Aplicar el Smooth Follow
            float newCameraX = LerpSmoothFollow(_cameraX, _playerX, SmoothFactor);
            
            // Actualizar la posición de la cámara
            _cameraX = newCameraX;

            // 3. Mostrar el estado
            Console.WriteLine($"[FRAME {frame:D2}] Cámara: {_cameraX:F2} | Jugador: {_playerX:F2} | Diferencia: {(_playerX - _cameraX):F2}");

            // Pausa pequeña para simular el tiempo entre "frames"
            Thread.Sleep(100); 
        }
        
        Console.WriteLine("\n--- Simulación Finalizada ---");
        #endregion



        // 1. Inicialización: Barra de Vida al 100%
        StatInterpolator hpBar = new StatInterpolator(100f);
        
        Console.WriteLine("--- 🟢 INICIO DE PARTIDA: HP 100/100 ---");

        // Simulamos un bucle de juego
        // Usaremos un deltaTime fijo para el ejemplo (0.1s = 100ms)
        float simulatedDeltaTime = 0.1f; 

        for (int frame = 0; frame <= 50; frame++)
        {
            // --- EVENTOS DEL JUEGO ---
            
            // En el frame 5: ¡DAÑO MASIVO! (El target baja instantáneamente)
            if (frame == 5)
            {
                Console.WriteLine("\n💥 ¡GOLPE CRÍTICO RECIBIDO! (Target baja a 30)");
                hpBar.TargetValue = 30f; 
            }

            // En el frame 30: ¡POCIÓN BEBIDA! (El target sube instantáneamente)
            if (frame == 30)
            {
                Console.WriteLine("\n🧪 ¡POCIÓN DE CURACIÓN! (Target sube a 80)");
                hpBar.TargetValue = 80f;
            }

            // --- LÓGICA DE ACTUALIZACIÓN (UPDATE) ---
            hpBar.Update(simulatedDeltaTime);

            // --- RENDERIZADO (VISUALIZACIÓN) ---
            // Solo mostramos logs cada cierto tiempo para no saturar
            // O cuando ocurre un evento importante
            if (frame % 2 == 0) // Mostrar cada 2 frames
            {
                Console.WriteLine($"[Frame {frame}] Visual HP: {hpBar.CurrentValue:F1} --> Target: {hpBar.TargetValue}");
            }
            
            // Pequeña pausa para dar sensación de tiempo real
            Thread.Sleep(50); // 50ms
        }
        
        Console.WriteLine("\n--- 🏁 FIN DE SIMULACIÓN ---");
    }

    static float Lerp(float a, float b, float t)
        => a + (b - a) * t;

    static Vector2 LerpVector2(Vector2 a, Vector2 b, float t)
        => new Vector2(
            a.X + (b.X - a.X) * t,
            a.Y + (b.Y - a.Y) * t
        );

    private static float LerpTime(float a, float b, float duration)
    {
        // 1. Obtener el tiempo transcurrido
        // Usamos TotalSeconds para que coincida con la duración en segundos.
        float elapsedTime = (float)_stopwatch.Elapsed.TotalSeconds;

        // 2. Calcular 't': la proporción del tiempo total transcurrido
        // Esto dará un valor, por ejemplo: 0.5 si ha pasado la mitad del tiempo.
        float t = elapsedTime / duration;

        // 3. Clamp (Sujetar) 't' entre 0 y 1
        // Esto asegura que la interpolación no vaya más allá de B, 
        // incluso si el tiempo transcurrido es mayor que la duración.
        if (t > 1.0f)
        {
            t = 1.0f;
        }
        else if (t < 0.0f)
        {
            t = 0.0f;
        }
        // También puedes usar: float t_clamped = Math.Clamp(t, 0.0f, 1.0f); en .NET Core / 5+

        // 4. Aplicar Lerp
        // Lerp(A, B, t) = A + (B - A) * t
        return a + (b - a) * t;
    }

    private static float LerpSmoothFollow(float a, float b, float t)
    {
        // La fórmula de Lerp: a + (b - a) * t
        return a + (b - a) * t;
    }
}



public class StatInterpolator
{
    // El valor que se muestra en pantalla (Visual)
    public float CurrentValue;
    
    // El valor real al que queremos llegar (Lógico)
    public float TargetValue;

    // Velocidad de interpolación (ajustable para hacer la barra más rápida o lenta)
    private float _speed = 5.0f; 

    // Constructor para iniciar valores
    public StatInterpolator(float initialValue)
    {
        CurrentValue = initialValue;
        TargetValue = initialValue;
    }

    // Simulamos el método Update de Unity
    public void Update(float deltaTime)
    {
        // Lerp(start, end, t)
        // Aquí 't' es (speed * deltaTime). 
        // Esto hace que el cambio sea independiente de los FPS.
        float t = _speed * deltaTime;
        
        // Clamp para evitar sobrepasos si el lag es gigante (opcional pero recomendado)
        if (t > 1f) t = 1f;

        CurrentValue = Lerp(CurrentValue, TargetValue, t);
    }

    // Nuestra función helper de Lerp manual
    private float Lerp(float a, float b, float t)
    {
        return a + (b - a) * t;
    }
}