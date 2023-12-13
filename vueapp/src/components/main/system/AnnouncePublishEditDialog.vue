<template>
    <v-dialog v-model="dialogVisible" max-width="800px" persistent>
        <v-card>
            <template v-slot:title>
                <v-icon icon="mdi-checkbox-marked-outline"
                        size="24"
                        color="secondary"
                        class="me-1 pb-1"></v-icon>
                <span class="text-h6 font-weight-bold" style="color: #199dba;">{{ formTitle }}</span>
            </template>

            <v-divider class="mt-3"></v-divider>

            <v-card-text>
                <v-window v-model="step">
                    <v-window-item :value="1">
                        <v-form ref="announcePublishFormRef">
                            <v-row>
                                <v-col cols="12">
                                    <div class="text-subtitle-1 text-medium-emphasis">主旨</div>
                                    <v-text-field v-model="announcePublishForm.Subject"
                                                  :rules="rules.required"
                                                  placeholder="請填寫主旨"
                                                  density="compact"
                                                  variant="outlined">
                                    </v-text-field>
                                </v-col>
                                <v-col cols="12">
                                    <div class="text-subtitle-1 text-medium-emphasis">截止日期(未填寫則永久公告)</div>
                                    <v-text-field v-model="announcePublishForm.ExpirDate"
                                                  density="compact"
                                                  variant="outlined"
                                                  type="date"
                                                  clearable></v-text-field>
                                </v-col>
                                <v-col cols="12">
                                    <QuillEditor theme="snow"
                                                 class="mx-auto"
                                                 contentType="html"
                                                 v-model:content="announcePublishForm.PublishContent"
                                                 placeholder="寫點什麼..."
                                                 :toolbar="toolbarOptions"
                                                 style="height: 320px" />
                                </v-col>
                            </v-row>
                        </v-form>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-card-item>
                            <div class="text-subtitle-1 text-medium-emphasis">附件</div>
                            <v-file-input v-model="announceFile"
                                          placeholder="Upload your documents"
                                          label="請選擇檔案"
                                          multiple
                                          prepend-icon="mdi-paperclip">
                                <template v-slot:selection="{ fileNames }">
                                    <template v-for="fileName in fileNames" :key="fileName">
                                        <v-chip size="small"
                                                label
                                                color="primary"
                                                class="me-2">
                                            {{ fileName }}
                                        </v-chip>
                                    </template>
                                </template>
                            </v-file-input>

                            <v-table>
                                <template v-slot:default>
                                    <tbody>
                                        <tr v-for="(item, index) in announcePublishFileData" :key="item.FileName">
                                            <td> <a href="#" @click="downloadFile(item.Path, item.FileName)">{{ item.FileName }}</a></td>
                                        </tr>
                                    </tbody>
                                </template>
                            </v-table>
                        </v-card-item>
                    </v-window-item>
                </v-window>
            </v-card-text>
            
            <v-card-actions class="d-flex bg-warning px-6 py-5">
                <v-btn class="me-auto" color="error" variant="flat" @click="closeDialog">關閉</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step > 1" @click="step--">上一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step < 2" @click="save" :loading="loading">下一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step > 1" @click="saveFile" :loading="loading">儲存</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type AnnouncePublishViewModel, type AnnouncePublish, type AnnouncePublishFileViewModel, type AnnouncePublishFile } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { QuillEditor } from '@vueup/vue-quill';
    import '@vueup/vue-quill/dist/vue-quill.snow.css';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => AnnouncePublishViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => AnnouncePublish | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>(); 
    
    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const step = ref(1);
    const announcePublishFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const announcePublishForm = ref<AnnouncePublishViewModel>({
        Id: 0,
        ExpirDate: null,
        Subject: '',
        PublishContent: '',
        AnnounceDate:''
    });
    const announceFile = ref<File[]>([]);
    const announcePublishFileData = ref<AnnouncePublishFile[] | null>([]);
    const myQuillEditor = ref(null)
    const toolbarOptions = [
        ['bold', 'italic', 'underline', 'strike'],
        ['blockquote', 'code-block'],
        [{ header: 1 }, { header: 2 }],
        [{ list: 'ordered' }, { list: 'bullet' }],
        [{ script: 'sub' }, { script: 'super' }],
        [{ indent: '-1' }, { indent: '+1' }],
        [{ direction: 'rtl' }],
        [{ size: ['small', false, 'large', 'huge'] }],
        [{ header: [1, 2, 3, 4, 5, 6, false] }],
        [{ color: [] }, { background: [] }],
        [{ font: [] }],
        [{ align: [] }],
        ['clean'],
        ['link', 'image'],
    ];

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增公告";
            announcePublishForm.value = newVal;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯公告";
            announcePublishForm.value.Id = newVal.Id;
            announcePublishForm.value.ExpirDate = formatDateToString(newVal.ExpirDate, { pattern: 'YYYY-MM-DD' });
            announcePublishForm.value.Subject = newVal.Subject;
            announcePublishForm.value.PublishContent = newVal.PublishContent;
            announcePublishForm.value.AnnounceDate = newVal.AnnounceDate;
            announcePublishFileData.value = newVal.AnnouncePublishFile || [];
        }
    });

    const save = () => {
        if (announcePublishForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await announcePublishFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/AnnouncePublish';
        const data = announcePublishForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                announcePublishForm.value.Id = response.Data;

                step.value++;
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const { valid } = await announcePublishFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/AnnouncePublish';
        const data = {
            ...announcePublishForm.value,
            ExpirDate: announcePublishForm.value.ExpirDate ? new Date(announcePublishForm.value.ExpirDate) : null
        };

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {

                step.value++;
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const saveFile = async () => {
        const url = '/api/Main/AnnouncePublishFile';
        const formData: AnnouncePublishFileViewModel = {
            Id: announcePublishForm.value.Id,
            FormFilesDTO: {
                Files: announceFile.value
            }
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, formData, 'formData');
            if (response.StatusCode === 201) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }

        loading.value = false;
    };

    const downloadFile = async (Path: string, FileName: string) => {
        const url = '/api/Main/AnnouncePublishFile';
        const param = { FilePath: Path };


        try {
            const response: ApiResponse<any> = await get<any>(url, param, 'blob');
            if (response instanceof Blob) {
                const _url = window.URL.createObjectURL(response);

                const link = document.createElement('a');
                link.href = _url;
                link.setAttribute('download', FileName);
                document.body.appendChild(link);
                link.click();
            } else {
                console.error('查無檔案');
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
