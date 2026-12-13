
(function () {
    const tokenInput = document.querySelector(
        '#antiForgeryForm input[name="__RequestVerificationToken"]'
    );

    if (!tokenInput) return;

    const token = tokenInput.value;

    document.querySelectorAll('.remove-favorite-btn').forEach(function (button) {

        button.addEventListener('click', async function () {

            button.disabled = true;

            try {
                const response = await fetch('/Home/ToggleFavorite', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': token
                    },
                    body: new URLSearchParams({
                        gameId: button.dataset.gameId,
                        __RequestVerificationToken: token
                    })
                });

                if (response.status === 401) {
                    window.location.href = '/Account/Login';
                    return;
                }

                if (!response.ok) {
                    alert('Favoriden çıkarma işlemi başarısız oldu.');
                    return;
                }

                const data = await response.json();

                if (!data.isFavorite) {
                    button.closest('.favorite-card').remove();

                    if (document.querySelectorAll('.favorite-card').length === 0) {
                        location.reload();
                    }
                }

            } catch (error) {
                alert('Bir bağlantı hatası oluştu.');
            } finally {
                button.disabled = false;
            }
        });
    });
})();
