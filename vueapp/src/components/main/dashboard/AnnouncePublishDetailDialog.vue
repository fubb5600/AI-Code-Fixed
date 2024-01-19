<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-item>
                <v-card-title class="d-flex align-center ma-2">
                    <span class="text-h6 font-weight-bold text-secondary text-ellipsis" align-center>{{ announcePublishForm.Subject }}</span>
                </v-card-title>
            </v-card-item>
            <v-card-text>
                <div class="d-flex align-items-center mt-2 ml-2">
                    <span class="font-weight-bold me-2">公告日期：</span>
                    <span class="font-weight-medium">{{ formatDateToString(announcePublishForm.AnnounceDate,{ pattern: 'YYYY-MM-DD HH:mm:ss'  }) }}</span>
                </div>
                <div class="mt-8 ml-2">
                    <span class="font-weight-bold">內容：</span>
                    <div class="content-box mt-3" v-html="announcePublishForm.PublishContent"></div>
                </div>
                <div class="mt-8 ml-2 mb-4">
                    <span class="font-weight-bold mt-3">附件：</span>
                    <v-list>
                        <v-list-item v-for="(item, index) in announcePublishFileData"
                                     :key="item.FileName"
                                     prepend-icon="mdi-paperclip"
                                     class="customPrepend">
                            <v-list-item-title>
                                <a href="#" @click="downloadFile(item.Path, item.FileName)">
                                    {{ item.FileName }}
                                </a>
                            </v-list-item-title>
                        </v-list-item>
                    </v-list>
                </div>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type AnnouncePublish, type AnnouncePublishViewModel, type AnnouncePublishFile } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
            type: Object as () => AnnouncePublish | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();


    const dialogVisible = ref(false);
    const announcePublishFileData = ref<AnnouncePublishFile[] | null>([]);
    const announcePublishForm = ref<AnnouncePublishViewModel>({
        Id: 0,
        ExpirDate: '',
        Subject: '',
        PublishContent: '',
        AnnounceDate:'',
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.detail, (newVal) => {
        if (newVal) {
            announcePublishForm.value = newVal;
            announcePublishFileData.value = newVal.AnnouncePublishFile;
        }
    });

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



<style scoped>
    .content-box {
        border-radius: .95rem;
        border: 1px dashed #ccc;
        padding: 20px;
    }

    .text-ellipsis {
        word-break: normal;
        width: auto;
        display: block;
        white-space: pre-wrap;
        word-wrap: break-word;
        overflow: hidden;
    }
</style>
