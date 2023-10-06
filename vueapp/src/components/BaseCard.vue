<template>
    <v-card>
        <v-card-title class="py-5 font-weight-black">{{ heading }}</v-card-title>

        <v-divider></v-divider>
        <div class="pa-5">
            <slot />
        </div>
    </v-card>
</template>

<script setup lang="ts">
    const props = defineProps({
        heading: String,
    });
</script>