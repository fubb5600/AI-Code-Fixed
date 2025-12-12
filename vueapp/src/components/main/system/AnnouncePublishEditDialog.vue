<template>
    <v-dialog v-model="dialogVisible" max-width="800px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-stepper v-model="step" flat>
                    <v-stepper-header color="secondary">
                        <v-stepper-item title="公告內容" :value="1" color="secondary" :complete="step > 1" />
                        <v-divider></v-divider>
                        <v-stepper-item title="檔案上傳" :value="2" color="secondary"/>
                    </v-stepper-header>
                    <v-divider></v-divider>
                    <v-stepper-window>
                        <v-stepper-window-item :value="1">
                            <v-form ref="announcePublishFormRef">
                                <v-container>
                                    <v-row no-gutters>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">主旨</div>
                                            <v-text-field v-model="announcePublishForm.Subject"
                                                          :rules="rules.required"
                                                          placeholder="請填寫主旨"
                                                          density="compact"
                                                          variant="outlined"
                                                          maxlength="50"
                                                          counter
                                                          >
                                            </v-text-field>
                                        </v-col>
                                        <v-col cols="12">
                                            <div class="font-weight-medium">截止日期(未填寫則永久公告)</div>
                                            <v-text-field v-model="announcePublishForm.ExpirDate"
                                                          :rules="rules.required3"
                                                          density="compact"
                                                          variant="outlined"
                                                          type="date"
                                                          clearable></v-text-field>
                                        </v-col>
                                        <v-col cols="12" class="mt-3">
                                            <QuillEditor theme="snow"
                                                         contentType="html"
                                                         v-model:content="announcePublishForm.PublishContent"
                                                         placeholder="寫點什麼..."
                                                         :toolbar="toolbarOptions"
                                                         style="height: 300px" 
                                                         @input="limitContentLength"/>
                                            <div class="text-right text-muted mt-1">
                                                {{ announcePublishForm.PublishContent.length }} / 200
                                            </div>
                                        </v-col>
                                    </v-row>
                                </v-container>
                            </v-form>
                        </v-stepper-window-item>
                        <v-stepper-window-item :value="2">
                            <v-card-item>
                                <div class="font-weight-medium">附件</div>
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

                                <v-list>
                                    <v-list-item v-for="(item, index) in announcePublishFileData"
                                                 :key="item.FileName">
                                       
                                        <v-list-item-title class="ml-5">
                                            <a href="#" @click="downloadFile(item.Path, item.FileName)">
                                                {{ item.FileName }}
                                            </a>
                                        </v-list-item-title>
                                    </v-list-item>
                                </v-list>
                            </v-card-item>
                        </v-stepper-window-item>
                    </v-stepper-window>
                </v-stepper>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" class="me-auto" v-if="step > 1" @click="step--">上一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step < 2" @click="save" :loading="loading">下一步</v-btn>
                <v-btn color="secondary" variant="flat" v-if="step > 1 && step < 3" @click="saveFile" :loading="loading">
                    {{announceFile.length > 0 ? '儲存' : '完成'}}
                </v-btn> 
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type AnnouncePublishViewModel, type AnnouncePublish, type FileViewModel, type AnnouncePublishFile } from '@/types/apiInterface';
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
    const announceFile = ref<File[]>([]);
    const announcePublishFileData = ref<AnnouncePublishFile[] | null>([]);
    const announcePublishFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const announcePublishForm = ref<AnnouncePublishViewModel>({
        Id: 0,
        ExpirDate: '',
        Subject: '',
        PublishContent: '',
        AnnounceDate:'',
    });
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
   
    const maxContentLength = ref(200);
    const limitContentLength = () => {
        if (announcePublishForm.value.PublishContent.length > maxContentLength.value) {
            var final = announcePublishForm.value.PublishContent.substring(0, maxContentLength.value);
            announcePublishForm.value.PublishContent = announcePublishForm.value.PublishContent.substring(0, maxContentLength.value);
        }
    };

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增公告";
            announcePublishForm.value = newVal;
            announceFile.value = [];
            step.value = 1;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯公告";
            announcePublishForm.value = newVal;
            announcePublishForm.value.ExpirDate = newVal.ExpirDate ? formatDateToString(newVal.ExpirDate, { pattern: 'YYYY-MM-DD' }) : '';
            announcePublishFileData.value = newVal.AnnouncePublishFile;
            announceFile.value = [];
            step.value = 1;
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
        const data = {
            ...announcePublishForm.value,
            ExpirDate: announcePublishForm.value.ExpirDate ? new Date(announcePublishForm.value.ExpirDate) : null
        };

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
        if (announceFile.value.length === 0) {
            confirmResult(true);
        }
        else {
            loading.value = true;

            const url = '/api/Main/AnnouncePublishFile';
            const formData: FileViewModel = {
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
        }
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
