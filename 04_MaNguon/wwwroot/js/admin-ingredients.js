(() => {
    'use strict';
    const list = document.querySelector('.admin-ingredient-list');
    if (!list) return;
    const search = document.getElementById('ingredient-search');
    const counter = document.getElementById('ingredient-count');
    const add = document.getElementById('add-ingredient');
    let activeRow = null;
    const normalize = value => value.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd');
    const refresh = () => {
        const rows = [...list.querySelectorAll('.admin-ingredient-row')];
        const query = normalize(search.value.trim());
        let visible = 0;
        rows.forEach(row => {
            row.hidden = !normalize(row.querySelector('label').textContent).includes(query);
            if (!row.hidden) visible++;
            row.classList.toggle('is-checked', row.querySelector('[type="checkbox"]').checked);
        });
        counter.textContent = `${rows.filter(row => row.querySelector('[type="checkbox"]').checked).length} thành phần đã chọn`;
        document.getElementById('ingredient-empty').hidden = visible > 0;
        add.disabled = !activeRow;
    };
    list.addEventListener('focusin', event => {
        const row = event.target.closest('.admin-ingredient-row');
        if (row) activeRow = row;
        refresh();
    });
    list.addEventListener('input', event => {
        const row = event.target.closest('.admin-ingredient-row');
        if (!row) return;
        if (event.target.matches('[type="text"], [type="number"]') && event.target.value.trim())
            row.querySelector('[type="checkbox"]').checked = true;
        refresh();
    });
    list.addEventListener('change', refresh);
    search.addEventListener('input', refresh);
    add.addEventListener('click', () => {
        if (!activeRow) return;
        const row = activeRow.cloneNode(true);
        const index = list.querySelectorAll('.admin-ingredient-row').length;
        row.querySelectorAll('input').forEach(input => {
            input.name = input.name.replace(/RemedyIngredients\[\d+\]/, `RemedyIngredients[${index}]`);
            input.removeAttribute('id');
            if (input.name.endsWith('.IngredientId')) input.value = '0';
            else if (input.type === 'checkbox') input.checked = true;
            else if (input.type !== 'hidden') input.value = '';
        });
        list.append(row);
        activeRow = row;
        refresh();
        row.querySelector('[type="text"]').focus();
    });
    refresh();
})();
