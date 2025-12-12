<script lang="ts" setup>
import Button from '@/components/Buttons/Button.vue';
import Select from '@/components/Inputs/Select.vue';
import { ref } from 'vue';

const creationStep = ref(1)

const referrals = ref<Array<any>>([])
const specialists = ref<Array<any>>([])

</script>

<template>
    <header class="h-24">
    <!-- header -->
    </header>

    <main class="flex w-screen">
        <header class="h-24">
    <!-- header -->
  </header>
        <div v-if="creationStep == 1">
            Step 1
            <label for="Referral"> Selecteer een doorverwijzing voor uw afspraak </label>
            <Select id="Referral" :data="referrals" noLabel></Select>
            <Button @click="creationStep++; console.log(creationStep)" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
                Volgende
            </Button>
        </div>
        <div v-if="creationStep == 2">
            Step 2
            <Button @click="creationStep--" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
                Terug
            </Button>
            <label for="Specialist"> Selecteer een specialist voor uw afspraak </label>
            <Select id="Specialist" :data="specialists" noLabel></Select>
            <Button @click="creationStep++" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
                Volgende
            </Button>
        </div>
        <div v-if="creationStep == 3">
            Step 3
            <Button @click="creationStep--" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
                Terug
            </Button>
        </div>
        <div v-if="creationStep == 4">
            Step 4
            <Button @click="creationStep--" class="w-full py-3 mt-4 bg-red-900 hover:bg-red-800 text-white font-bold rounded-lg transition-colors">
                Terug
            </Button>
        </div>
    </main>
</template>