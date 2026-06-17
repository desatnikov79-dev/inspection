 document.addEventListener('DOMContentLoaded', () => {
        console.log('📜 Скрипт загружен, DOM готов!');

        // --- 1. ЗАПОЛНЕНИЕ СПИСКА УЛИЦ ---
        const streetsArray = [
            "40 лет Победы", "60 лет Октября", "Базарная", "Бебеля", "Белова",
            "Беляева", "Береговая", "Березовая", "Березовская", "Больничный",
            "Большакова", "Буханова", "Верхняя", "Вокзальная", "Волкова",
            "Ворошилова", "Высоцкого", "Гагарина", "Горохова", "Горького",
            "Дачная", "Дзержинского", "Добровольского", "Дорожная", "Дружбы",
            "Есенина", "Железнодорожная", "Зеленая", "Калинина", "Карла Маркса",
            "Кирова", "Кирпичная", "Комарова", "Коммунистическая", "Кооперативная",
            "Короленко", "Красноармейская", "Культуры", "Ленина", "Луговая",
            "Майский", "Марунова", "Маяковского", "Механизаторов", "Мира",
            "Мичуринская", "Молодежная", "Московская", "Набережная", "Нагорная",
            "Некрасова", "Нижняя", "Новая", "Октябрьская", "Пайкова", "Панфилова",
            "Папанина", "Пацаева", "Пионерская", "Победы", "Полевая",
            "Привокзальная", "Пристанская", "Пролетарская", "Пушкина", "Родионова",
            "Ручина", "Садовая", "Садовый", "Сахарова", "Свердлова", "Свободы",
            "Симонова", "Синявина", "Советская", "Спартаковская", "Специалистов",
            "Сплавной", "Строителей", "Суворова", "тер. СО Ветлуга-1", "Толстого",
            "Транспортный", "Труда", "Угловая", "Фадеева", "Февральская",
            "Центральная", "Чапаева", "Чехова", "Чкалова", "Широкова", "Школьная",
            "Щукина", "Юбилейная", "Южная"
        ];

        const selectElement = document.getElementById("street");
        if (selectElement) {
            streetsArray.forEach(streetName => {
                const option = document.createElement('option');
                option.value = streetName;
                option.textContent = streetName;
                selectElement.appendChild(option);
            });
            console.log(`✅ Список улиц заполнен: ${streetsArray.length} улиц.`);
        } else {
            console.error('❌ ОШИБКА: Не найден элемент <select id="street"> в HTML!');
        }

        // Вспомогательная функция для получения значения радио-кнопки
        function getRadioValue(name) {
            const radio = document.querySelector(`input[name="${name}"]:checked`);
            return radio ? radio.value : null;
        }

        // --- 2. ОБРАБОТЧИК ОТПРАВКИ ФОРМЫ ---
        const form = document.getElementById('inspectionForm');
        
        if (!form) {
            console.error('❌ КРИТИЧЕСКАЯ ОШИБКА: Форма с id="inspectionForm" не найдена!');
            return;
        }

        form.addEventListener('submit', async (e) => {
            e.preventDefault(); 
            
            const messageDiv = document.getElementById('message');
            if (!messageDiv) {
                console.error('❌ ОШИБКА: Блок сообщений #message не найден!');
                return;
            }

            // Сброс сообщения
            messageDiv.style.display = 'block';
            messageDiv.className = 'info'; // Класс для стиля (можно убрать, если нет CSS)
            messageDiv.innerText = '⏳ Отправка данных...';

           try {
        const streetSelect = document.getElementById('street');
        // Ищем выбранную радио-кнопку
        const streetTypeRadio = document.querySelector('input[name="streetType"]:checked');

        // 1. ЖЁСТКАЯ ПРОВЕРКА: Если кнопка не найдена - ошибка
        if (!streetTypeRadio) {
            throw new Error('❌ Не выбрана радио-кнопка типа улицы! Проверьте HTML name="streetType".');
        }

        const selectedStreetType = streetTypeRadio.value;
        
        // 🔥 ГЛАВНАЯ ПРОВЕРКА: Смотрим в консоль браузера (F12)
        console.log('🔍 ВЫБРАННЫЙ ТИП УЛИЦЫ:', selectedStreetType); 
        
        if (!selectedStreetType) {
            throw new Error('❌ Значение типа улицы пустое!');
        }

        const selectedUlica = streetSelect ? streetSelect.value : '';
        if (!selectedUlica) {
             throw new Error('❌ Не выбрана улица из списка.');
        }

        function getRadioValue(name) {
            const radio = document.querySelector(`input[name="${name}"]:checked`);
            return radio ? radio.value : null;
        }




                // 2. СОБИРАЕМ ДАННЫЕ В JSON
                const formData = {
                    dateValue: document.getElementById('dateValue').value,
                    FIO: document.getElementById('fioInput').value.trim(),
                    CheckType: document.getElementById('CheckType').value,
                    Kanal: document.getElementById('Kanal').value,
                    pomeshchenie: document.getElementById('pomeshchenie').value,
                    zdanie: document.getElementById('zdanie').value, 
                    etaj: document.getElementById('etaj').value,
                    gorod: document.getElementById('gorod').value,
                     StreetType: selectedStreetType,
                    ulica: selectedUlica,            // Будет: "Набережная"               
                    dom: document.getElementById('dom').value,
                    kotel: document.getElementById('kotel').value,
                    Plita: document.getElementById('Plita').value,

                    // Параметры помещения
                    areaVent: parseFloat(document.getElementById('areaVent').value) || null,
                    Visota: parseFloat(document.getElementById('Visota').value) || null,
                    volume: parseFloat(document.getElementById('volume').value) || null,
                
                    // Погодные условия
                    temperature: parseFloat(document.getElementById('temperature').value) || null,
                    pressure: parseFloat(document.getElementById('pressure').value) || null,
                    windDirection: document.getElementById('windDirection').value,

                    // Канал 1
                    channel_type: getRadioValue('channel_type'),
                    MatKanala1: document.getElementById('MatKanala1').value,
                    SechenKanala1: document.getElementById('SechenKanala1').value,
                    speed: parseFloat(document.getElementById('speed').value) || null,
                    pa: parseFloat(document.getElementById('pa').value) || null,

                    // Канал 2
                    ChannelType2: getRadioValue('ChannelType2'),
                    MatKanala2: document.getElementById('MatKanala2').value,
                    SechenKanala2: document.getElementById('SechenKanala2').value,
                    speed2: parseFloat(document.getElementById('speed2').value) || null,
                    pa2: parseFloat(document.getElementById('pa2').value) || null,

                    // Канал 3
                    ChannelType3: getRadioValue('ChannelType3'),
                    MatKanala3: document.getElementById('MatKanala3').value,
                    SechenKanala3: document.getElementById('SechenKanala3').value,
                    speed3: parseFloat(document.getElementById('speed3').value) || null,
                    pa3: parseFloat(document.getElementById('pa3').value) || null
                };

                console.log('📦 ОТПРАВЛЯЕМ ДАННЫЕ (JSON):', formData);

                // 3. Отправляем запрос
                const response = await fetch('https://localhost:7001/api/records', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(formData) 
                });

                const result = await response.json();

                if (response.ok) {
                    messageDiv.innerText = `✅ Успешно! ID записи: ${result.id}`;
                    messageDiv.className = 'success';
                    form.reset(); // Очищаем форму
                    console.log('🎉 Данные сохранены:', result);
                } else {
                    messageDiv.innerText = `❌ Ошибка сервера: ${result.message || 'Неизвестная ошибка'}`;
                    messageDiv.className = 'error';
                    console.error('😕 Ошибка сохранения:', result);
                }
            } catch (error) {
                messageDiv.innerText = `❌ Клиентская ошибка: ${error.message}`;
                messageDiv.className = 'error';
                console.error('💥 Критическая ошибка JS:', error);
            }
        });
    });