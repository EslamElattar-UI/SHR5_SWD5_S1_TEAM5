(() => {
    const root = document.getElementById('pos-app');
    if (!root) return;

    const urls = {
        search: root.dataset.searchUrl,
        alternatives: root.dataset.alternativesUrl,
        warnings: root.dataset.warningsUrl,
        checkout: root.dataset.checkoutUrl
    };
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    const $ = id => document.getElementById(id);
    const searchInput = $('searchInput');
    const searchMessage = $('searchMessage');
    const searchResults = $('searchResults');
    const alternativesPanel = $('alternativesPanel');
    const alternativesTitle = $('alternativesTitle');
    const alternativesList = $('alternativesList');
    const cartBody = $('cartBody');
    const cartEmpty = $('cartEmpty');
    const cartTotal = $('cartTotal');
    const warningsPanel = $('warningsPanel');
    const ackBox = $('ackBox');
    const ackCheck = $('ackCheck');
    const checkoutBtn = $('checkoutBtn');
    const checkoutMessage = $('checkoutMessage');

    // medicineId -> { id, name, price, available, requiresPrescription, qty }
    const cart = new Map();
    let warnings = { interactions: [], prescriptionItems: [], hasWarnings: false };
    let searchSeq = 0;
    let warningsSeq = 0;

    // ---------- helpers ----------
    const money = n => Number(n).toFixed(2);

    // Builds DOM with textContent only (no innerHTML), so medicine names can't inject markup.
    function el(tag, attrs = {}, ...children) {
        const node = document.createElement(tag);
        for (const [key, value] of Object.entries(attrs)) {
            if (key === 'class') node.className = value;
            else if (key.startsWith('on')) node.addEventListener(key.slice(2), value);
            else node.setAttribute(key, value);
        }
        for (const child of children) node.append(child);
        return node;
    }

    function debounce(fn, ms) {
        let timer;
        return (...args) => {
            clearTimeout(timer);
            timer = setTimeout(() => fn(...args), ms);
        };
    }

    function severityClass(severity) {
        const s = (severity || '').toLowerCase();
        if (/(severe|high|major|contra|critical|خطير|شديد|عالي|ممنوع)/.test(s)) return 'alert-danger';
        if (/(moderate|medium|متوسط)/.test(s)) return 'alert-warning';
        return 'alert-info';
    }

    function showCheckoutMessage(text, kind) {
        checkoutMessage.replaceChildren(el('div', { class: `alert alert-${kind} py-2 mb-0` }, text));
    }

    // ---------- search ----------
    async function runSearch(q) {
        const seq = ++searchSeq;
        const res = await fetch(`${urls.search}?q=${encodeURIComponent(q)}`);
        const data = res.ok ? await res.json() : [];
        return seq === searchSeq ? data : null; // null = a newer search superseded this one
    }

    function renderResults(results) {
        searchResults.replaceChildren();
        if (results.length === 0) {
            searchMessage.textContent = 'لا توجد نتائج مطابقة.';
            return;
        }
        searchMessage.textContent = '';

        for (const item of results) {
            const out = item.available <= 0;
            const info = el('div', { class: 'me-auto' },
                el('div', { class: 'fw-semibold' }, item.name),
                el('div', { class: 'small text-muted' },
                    `${item.activeIngredient || 'بدون مادة فعالة'} • ${money(item.price)} • المتاح: ${item.available}`));

            const badges = el('div', { class: 'd-flex gap-1 mx-2' });
            if (item.requiresPrescription) badges.append(el('span', { class: 'badge text-bg-warning' }, 'روشتة'));
            if (out) badges.append(el('span', { class: 'badge text-bg-secondary' }, 'غير متوفر'));

            const addBtn = el('button', {
                type: 'button',
                class: 'btn btn-sm btn-primary',
                onclick: () => addToCart(item)
            }, 'إضافة');
            if (out) addBtn.disabled = true;

            const altBtn = el('button', {
                type: 'button',
                class: `btn btn-sm ${out ? 'btn-warning' : 'btn-outline-secondary'}`,
                onclick: () => showAlternatives(item)
            }, 'بدائل');

            searchResults.append(
                el('div', { class: 'list-group-item d-flex align-items-center' },
                    info, badges, el('div', { class: 'd-flex gap-1' }, addBtn, altBtn)));
        }
    }

    const onType = debounce(async () => {
        const q = searchInput.value.trim();
        if (!q) {
            searchResults.replaceChildren();
            searchMessage.textContent = '';
            return;
        }
        const results = await runSearch(q);
        if (results) renderResults(results);
    }, 250);

    searchInput.addEventListener('input', onType);

    // Enter = scanner flow: a single match is added straight to the cart.
    searchInput.addEventListener('keydown', async e => {
        if (e.key !== 'Enter') return;
        e.preventDefault();
        const q = searchInput.value.trim();
        if (!q) return;

        const results = await runSearch(q);
        if (!results) return;
        renderResults(results);

        if (results.length === 1) {
            if (results[0].available > 0) {
                addToCart(results[0]);
                searchInput.value = '';
                searchResults.replaceChildren();
                searchMessage.textContent = '';
            } else {
                searchMessage.textContent = `«${results[0].name}» غير متوفر حاليًا. هذه بدائله:`;
                showAlternatives(results[0]);
            }
        }
        searchInput.focus();
    });

    // ---------- alternatives ----------
    async function showAlternatives(item) {
        const res = await fetch(`${urls.alternatives}?medicineId=${item.id}`);
        const list = res.ok ? await res.json() : [];

        alternativesTitle.textContent = item.activeIngredient
            ? `بدائل «${item.name}» (${item.activeIngredient})`
            : `بدائل «${item.name}»`;
        alternativesList.replaceChildren();

        if (list.length === 0) {
            alternativesList.append(el('div', { class: 'text-muted small' },
                'لا توجد بدائل متاحة بنفس المادة الفعالة.'));
        }
        for (const alt of list) {
            alternativesList.append(
                el('div', { class: 'list-group-item d-flex align-items-center' },
                    el('div', { class: 'me-auto' },
                        el('div', { class: 'fw-semibold' }, alt.name),
                        el('div', { class: 'small text-muted' }, `${money(alt.price)} • المتاح: ${alt.available}`)),
                    el('button', {
                        type: 'button',
                        class: 'btn btn-sm btn-primary',
                        onclick: () => addToCart(alt)
                    }, 'إضافة')));
        }
        alternativesPanel.classList.remove('d-none');
    }

    $('alternativesClose').addEventListener('click', () => alternativesPanel.classList.add('d-none'));

    // ---------- cart ----------
    function addToCart(item) {
        if (item.available <= 0) {
            searchMessage.textContent = `«${item.name}» غير متوفر حاليًا.`;
            showAlternatives(item);
            return;
        }
        const existing = cart.get(item.id);
        const wanted = (existing ? existing.qty : 0) + 1;

        if (wanted > item.available) {
            searchMessage.textContent = `المتاح من «${item.name}» هو ${item.available} فقط.`;
            showAlternatives(item);
            return;
        }
        cart.set(item.id, existing
            ? { ...existing, available: item.available, qty: wanted }
            : { id: item.id, name: item.name, price: item.price, available: item.available,
                requiresPrescription: item.requiresPrescription, qty: 1 });
        onCartChanged();
    }

    function setQty(id, value) {
        const line = cart.get(id);
        if (!line) return;
        let qty = parseInt(value, 10);
        if (Number.isNaN(qty) || qty < 1) qty = 1;
        if (qty > line.available) {
            qty = line.available;
            searchMessage.textContent = `المتاح من «${line.name}» هو ${line.available} فقط.`;
            showAlternatives({ id: line.id, name: line.name, activeIngredient: null });
        }
        line.qty = qty;
        onCartChanged();
    }

    function removeLine(id) {
        cart.delete(id);
        onCartChanged();
    }

    function renderCart() {
        cartBody.replaceChildren();
        let total = 0;

        for (const line of cart.values()) {
            const lineTotal = line.qty * line.price;
            total += lineTotal;

            const qtyInput = el('input', {
                type: 'number', min: '1', max: String(line.available),
                class: 'form-control form-control-sm', value: String(line.qty),
                onchange: e => setQty(line.id, e.target.value)
            });

            cartBody.append(el('tr', {},
                el('td', {}, line.name,
                    line.requiresPrescription ? el('span', { class: 'badge text-bg-warning ms-1' }, 'روشتة') : ''),
                el('td', {}, money(line.price)),
                el('td', {}, qtyInput),
                el('td', {}, money(lineTotal)),
                el('td', {}, el('button', {
                    type: 'button', class: 'btn btn-sm btn-outline-danger',
                    'aria-label': 'حذف', onclick: () => removeLine(line.id)
                }, '×'))));
        }

        cartEmpty.classList.toggle('d-none', cart.size > 0);
        cartTotal.textContent = money(total);
    }

    // ---------- warnings (interactions + Rx) ----------
    async function refreshWarnings() {
        const seq = ++warningsSeq;
        if (cart.size === 0) {
            warnings = { interactions: [], prescriptionItems: [], hasWarnings: false };
        } else {
            const query = [...cart.keys()].map(id => `ids=${id}`).join('&');
            const res = await fetch(`${urls.warnings}?${query}`);
            if (seq !== warningsSeq) return; // a newer cart state superseded this call
            if (res.ok) warnings = await res.json();
        }
        renderWarnings();
    }

    function renderWarnings() {
        warningsPanel.replaceChildren();

        for (const w of warnings.interactions) {
            warningsPanel.append(el('div', { class: `alert ${severityClass(w.severity)} py-2` },
                el('div', { class: 'fw-bold' },
                    `تداخل دوائي: ${w.medicine1Name} + ${w.medicine2Name}`),
                el('div', { class: 'small' }, `درجة الخطورة: ${w.severity || 'غير محددة'}`),
                el('div', { class: 'small' }, w.description)));
        }

        if (warnings.prescriptionItems.length > 0) {
            const names = warnings.prescriptionItems.map(p => p.name).join('، ');
            warningsPanel.append(el('div', { class: 'alert alert-warning py-2' },
                el('div', { class: 'fw-bold' }, 'أدوية تُصرف بروشتة'),
                el('div', { class: 'small' }, `تأكد من وجود الروشتة قبل صرف: ${names}`)));
        }

        ackBox.classList.toggle('d-none', !warnings.hasWarnings);
        ackCheck.checked = false;
        updateCheckoutState();
    }

    function updateCheckoutState() {
        checkoutBtn.disabled = cart.size === 0 || (warnings.hasWarnings && !ackCheck.checked);
    }
    ackCheck.addEventListener('change', updateCheckoutState);

    function onCartChanged() {
        renderCart();
        updateCheckoutState();
        refreshWarnings();
    }

    // ---------- checkout ----------
    checkoutBtn.addEventListener('click', async () => {
        checkoutBtn.disabled = true;
        checkoutMessage.replaceChildren();

        const payload = {
            items: [...cart.values()].map(l => ({ medicineId: l.id, quantity: l.qty })),
            acknowledged: ackCheck.checked
        };

        try {
            const res = await fetch(urls.checkout, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify(payload)
            });
            const data = await res.json().catch(() => ({}));

            if (!res.ok) {
                showCheckoutMessage(data.error || 'تعذّر إتمام البيع. حاول مرة أخرى.', 'danger');
                if (res.status === 409 && data.warnings) {
                    warnings = data.warnings;
                    warnings.hasWarnings = true;
                    renderWarnings();
                }
                return;
            }

            cart.clear();
            onCartChanged();
            showCheckoutMessage(
                `تم إتمام البيع. رقم الفاتورة: ${data.saleId} — الإجمالي: ${money(data.totalAmount)}`, 'success');
            // Hook for the Receipt page (UI & Reports): redirect or open it here using data.saleId.
            searchInput.focus();
        } catch {
            showCheckoutMessage('تعذّر الاتصال بالخادم.', 'danger');
        } finally {
            updateCheckoutState();
        }
    });

    renderCart();
})();
