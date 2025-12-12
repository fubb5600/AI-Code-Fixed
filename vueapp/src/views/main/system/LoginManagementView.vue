<template>
    <div class="pa-4">
        <v-card>
            <v-card-title class="text-h6 d-flex align-center justify-space-between">
                <span>登入管理</span>
                <div class="d-flex align-center ga-2">
                    <v-btn size="small" @click="dlg.import = true" v-permission="[68]">匯入 Excel</v-btn>
                </div>
            </v-card-title>

            <v-card-text>
                <v-form @submit.prevent="onQuery">
                    <div class="d-flex flex-wrap ga-3">
                        <v-text-field v-model="query.keyword" label="關鍵字（人名）" clearable hide-details class="flex-1-1-240" />
                        <v-text-field v-model="query.dateS" label="開始日期（可留空）" type="date" hide-details class="flex-1-1-160" />
                        <v-text-field v-model="query.dateE" label="結束日期（可留空）" type="date" hide-details class="flex-1-1-160" />
                        <v-btn type="submit" :loading="loading" class="my-auto" variant="flat">查詢</v-btn>
                        <v-btn class="my-auto" variant="text" @click="onReset" :disabled="loading">重設</v-btn>
                    </div>
                </v-form>
            </v-card-text>

            <v-divider />

            <v-card-text>
                <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>
                <div class="mb-2 text-medium-emphasis">筆數：{{ items.length }}</div>

                <v-data-table :headers="headers"
                              :items="items"
                              :loading="loading"
                              item-key="name"
                              :items-per-page="50"
                              hover
                              class="elevation-1 fixed-cols">
                    <template #loading>
                        <div class="pa-6 text-medium-emphasis">讀取中…</div>
                    </template>
                    <template #no-data>
                        <div class="pa-6 text-medium-emphasis">目前沒有資料。</div>
                    </template>
                </v-data-table>
            </v-card-text>
        </v-card>

        <!-- 匯入對話框 -->
        <v-dialog v-model="dlg.import" max-width="520">
            <v-card>
                <v-card-title class="text-h6">匯入 Excel</v-card-title>
                <v-card-text>
                    <v-file-input v-model="upload.file"
                                  label="選擇 Excel 檔（.xlsx/.xls）"
                                  :multiple="false"
                                  accept=".xlsx,.xls,application/vnd.ms-excel,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                                  prepend-icon="mdi-microsoft-excel"
                                  :disabled="upload.loading"
                                  show-size
                                  variant="underlined"
                                  hide-details />
                    <div class="text-medium-emphasis mt-2">表頭請包含 姓名 / 登入時間。</div>
                    <v-alert v-if="upload.error" type="error" variant="tonal" class="mt-3">{{ upload.error }}</v-alert>
                </v-card-text>
                <v-card-actions>
                    <v-spacer />
                    <v-btn variant="text" @click="dlg.import=false" :disabled="upload.loading">取消</v-btn>
                    <v-btn variant="flat" :loading="upload.loading" @click="doImport">上傳匯入</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>

        <!-- 匯入結果對話框 -->
        <v-dialog v-model="dlg.result" max-width="720">
            <v-card>
                <v-card-title class="text-h6">匯入結果</v-card-title>
                <v-card-text>
                    <v-alert v-if="result.failed===0" type="success" variant="tonal">匯入成功！</v-alert>
                    <v-alert v-else type="warning" variant="tonal" class="mb-3">部分資料失敗（僅顯示前 50 筆）。</v-alert>
                    <v-data-table v-if="result.errors && result.errors.length"
                                  :headers="errHeaders"
                                  :items="result.errors"
                                  :items-per-page="10"
                                  class="elevation-1" />
                </v-card-text>
                <v-card-actions>
                    <v-spacer />
                    <v-btn variant="flat" @click="dlg.result=false">關閉</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>
    </div>
</template>

<script setup>
    import { onMounted, reactive, ref } from 'vue';

    /** ✅ 自動帶上虛擬目錄：prod 會是 /MYGIS/，dev 是 / */
    const ROOT = (import.meta.env.BASE_URL || '/').replace(/\/?$/, '/'); // 確保結尾有 /
    const API = (p) => `${ROOT}api${p}`;  // dev -> /api/...；prod -> /MYGIS/api/...

    const API_URL = API('/Main/AddTime/query');
    const IMPORT_URL = API('/Main/AddTime/import');

    const headers = [
        { text: '人名', value: 'name', title: '人名', key: 'name', align: 'start' },
        { text: '日期', value: 'date', title: '日期', key: 'date' }
    ];

    const items = ref([]); const loading = ref(false); const error = ref('');
    const query = reactive({ keyword: '', dateS: '', dateE: '' });

    const dlg = reactive({ import: false, result: false });
    const upload = reactive({ file: null, loading: false, error: '' });
    const result = reactive({ total: 0, inserted: 0, failed: 0, errors: [] });

    const errHeaders = [
        { title: '列號', key: 'row', value: 'row' },
        { title: '原因', key: 'reason', value: 'reason' },
        { title: 'Name', key: 'name', value: 'name' },
        { title: 'Date', key: 'date', value: 'date' }
    ];

    function getKey(obj, candidates) {
        for (const k of candidates) if (Object.prototype.hasOwnProperty.call(obj, k)) return k;
        const lc = Object.fromEntries(Object.keys(obj).map(k => [k.toLowerCase(), k])); for (const k of candidates) if (lc[k.toLowerCase()]) return lc[k.toLowerCase()]; return null;
    }
    function findFirstObjectArray(payload, depth = 0) {
        if (!payload || depth > 6) return null; if (Array.isArray(payload)) { if (!payload.length) return payload; if (typeof payload[0] === 'object' && payload[0] !== null) return payload; }
        if (typeof payload === 'object') {
            for (const k of Object.keys(payload)) { const v = payload[k]; if (Array.isArray(v) && (!v.length || typeof v[0] === 'object')) return v; }
            for (const k of Object.keys(payload)) { const v = payload[k]; if (v && typeof v === 'object') { const f = findFirstObjectArray(v, depth + 1); if (f) return f; } }
        } return null;
    }
    function toMinuteStrict(val) {
        if (val == null) return ''; const s = String(val).trim().replace('T', ' ').replace(/\s+/g, ' ');
        const dm = s.match(/(\d{4})[-/](\d{1,2})[-/](\d{1,2})/); if (!dm) return s; const y = dm[1], m = String(+dm[2]).padStart(2, '0'), d = String(+dm[3]).padStart(2, '0');
        const tail = s.slice(dm.index + dm[0].length); const tm = tail.match(/(\d{1,2}):(\d{1,2})/); if (!tm) return `${y}-${m}-${d}`; const hh = String(+tm[1]).padStart(2, '0'), mm = String(+tm[2]).padStart(2, '0');
        return `${y}-${m}-${d} ${hh}:${mm}`;
    }
    function mapToNameDateMinute(row) {
        const nameK = getKey(row, ['name', 'Name', 'NAME', 'user', 'User', 'USER']);
        const dateK = getKey(row, ['DATE', 'Date', 'date', 'LogTime', 'logTime', 'CreatedAt', 'createdAt']); const raw = dateK ? row[dateK] : ''; return { name: nameK ? (row[nameK] ?? '') : '', date: toMinuteStrict(raw) };
    }

    async function fetchData() {
        loading.value = true; error.value = ''; items.value = [];
        try {
            const params = new URLSearchParams();
            if (query.keyword) params.set('Keyword', query.keyword);
            if (query.dateS) params.set('DateS', query.dateS);
            if (query.dateE) params.set('DateE', query.dateE);
            const qs = params.toString();
            const url = qs ? `${API_URL}?${qs}` : API_URL;

            // 除錯：實際打到哪個 URL
            console.debug('[LoginManagement] GET', url);

            const resp = await fetch(url, { headers: { Accept: 'application/json' } });
            const ct = resp.headers.get('content-type') || ''; const text = await resp.text();
            if (!resp.ok) throw new Error(`HTTP ${resp.status}: ${text.slice(0, 300)}`);
            if (!ct.includes('json')) throw new Error('API 回傳的不是 JSON');

            const json = text ? JSON.parse(text) : {}; const payload = (json && (json.data || json.result || json.response)) || json || {};
            let rows = (Array.isArray(payload?.items) && payload.items) || (Array.isArray(payload?.data?.items) && payload.data.items) || null;
            if (!rows) rows = findFirstObjectArray(payload); if (!rows && Array.isArray(payload)) rows = payload;
            if (!rows) throw new Error('找不到可用資料列');
            items.value = rows.map(mapToNameDateMinute);
        } catch (e) { console.error(e); error.value = String(e.message || e); } finally { loading.value = false; }
    }
    function onQuery() { fetchData(); }
    function onReset() { query.keyword = ''; query.dateS = ''; query.dateE = ''; fetchData(); }
    onMounted(fetchData);

    async function doImport() {
        upload.error = ''; let file = null; if (Array.isArray(upload.file)) file = upload.file[0] ?? null; else file = upload.file;
        if (!file) { upload.error = '請選擇要上傳的 Excel 檔案。'; return; }
        upload.loading = true;
        try {
            const fd = new FormData(); fd.append('file', file, file.name);
            const url = IMPORT_URL;
            console.debug('[LoginManagement] POST', url);
            const resp = await fetch(url, { method: 'POST', body: fd });
            const raw = await resp.text(); let json = null; try { json = raw ? JSON.parse(raw) : null; } catch { }
            if (!resp.ok) { const src = (json && (json.data || json.result || json.response)) || json || {}; const msg = (src && (src.message || src.detail)) || raw || `HTTP ${resp.status}`; upload.error = typeof msg === 'string' ? msg : JSON.stringify(msg); return; }
            const payload = (json && (json.data || json.result || json.response)) || json || {}; const n = (v) => Number.isFinite(+v) ? +v : 0;
            result.total = n(payload.total); result.inserted = n(payload.inserted); result.failed = n(payload.failed); result.errors = Array.isArray(payload.errors) ? payload.errors : [];
            dlg.import = false; dlg.result = true; await fetchData();
        } catch (e) { upload.error = e?.message || String(e); } finally { upload.loading = false; upload.file = null; }
    }
</script>

<style scoped>
    :deep(table) {
        table-layout: fixed;
        width: 100%;
    }

    :deep(th:nth-child(1)), :deep(td:nth-child(1)) {
        width: 50%;
    }

    :deep(th:nth-child(2)), :deep(td:nth-child(2)) {
        width: 50%;
    }

    :deep(td) {
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
    }

    .flex-1-1-240 {
        flex: 1 1 240px;
    }

    .flex-1-1-160 {
        flex: 1 1 160px;
    }
</style>
