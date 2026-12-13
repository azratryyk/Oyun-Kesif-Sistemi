
(function () {
    const aramaKutusu = document.getElementById('gameSearch');
    const oyunKartlari = document.querySelectorAll('.game-card');
    const searchButton = document.getElementById('searchButton');

    if (!aramaKutusu || !searchButton) return;

    function oyunlariFiltrele() {
        const aranan = aramaKutusu.value.toLowerCase().trim();

        oyunKartlari.forEach(function (kart) {
            const metin = kart.innerText.toLowerCase();
            kart.style.display = metin.includes(aranan) ? '' : 'none';
        });
    }

    aramaKutusu.addEventListener('input', oyunlariFiltrele);
    searchButton.addEventListener('click', oyunlariFiltrele);

    const tokenInput = document.querySelector(
        '#antiForgeryForm input[name="__RequestVerificationToken"]'
    );

    if (!tokenInput) return;

    const token = tokenInput.value;

    document.querySelectorAll('.favori-btn').forEach(function (buton) {
        buton.addEventListener('click', async function () {
            buton.disabled = true;

            try {
                const response = await fetch('/Home/ToggleFavorite', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': token
                    },
                    body: new URLSearchParams({
                        gameId: buton.dataset.gameId,
                        __RequestVerificationToken: token
                    })
                });

                if (response.status === 401) {
                    window.location.href = '/Account/Login';
                    return;
                }

                if (!response.ok) {
                    alert('Favori işlemi gerçekleştirilemedi.');
                    return;
                }

                const data = await response.json();

                if (data.isFavorite) {
                    buton.textContent = '♥ Favorilerde';
                    buton.classList.remove('btn-outline-danger');
                    buton.classList.add('btn-danger');
                } else {
                    buton.textContent = '♡ Favorilere ekle';
                    buton.classList.remove('btn-danger');
                    buton.classList.add('btn-outline-danger');
                }
            } catch (error) {
                alert('Bir bağlantı hatası oluştu.');
            } finally {
                buton.disabled = false;
            }
        });
    });
})();
