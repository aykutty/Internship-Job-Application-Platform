import { Component, OnInit, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';

export enum Pozisyon {
  Yazilim = 'yazilim',
  Tasarim = 'tasarim',
  Pazarlama = 'pazarlama',
  Veri = 'veri',
  Proje = 'proje'
}

export enum StajDepartman {
  Yazilim = 'yazilim',
  Tasarim = 'tasarim',
  Pazarlama = 'pazarlama',
  Veri = 'veri',
  Proje = 'proje'
}

export enum StajTipi {
  Zorunlu = 'zorunlu',
  Gonullu = 'gonullu'
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit, AfterViewChecked {
  selectedForm: 'staj' | 'is' | null = null;
  currentStep = 1;

  formData: any = {
    ad: '',
    soyad: '',
    email: '',
    telefon: '',
    adres: '',
    fotograf: '',
    departman: '',
    stajBaslangic: '',
    stajBitis: '',
    stajSuresi: '',
    stajTipi: '',
    teknikBeceriler: '',
    dilAdi: '',
    dilSeviye: '',
    sertifikalar: '',
    msoffice: '',
    adobe: '',
    digerYetenekler: '',
    okul: '',
    bolum: '',
    sinif: '',
    gpa: '',
    cv: '',
    digerBelgeler: ''
  };

  isFormData: any = {
    ad: '',
    soyad: '',
    cinsiyet: '',
    dogumTarihi: '',
    telefon: '',
    email: '',
    adres: '',
    egitimDurumu: '',
    okulAdi: '',
    bolum: '',
    mezuniyetYili: '',
    isyeri: '',
    pozisyon: '',
    calismaBaslangic: '',
    calismaBitis: '',
    kazanilanlar: '',
    referansAd: '',
    referansPozisyon: '',
    referansKurum: '',
    referansTelefon: '',
    referansEmail: ''
  };

  currentIsStep = 1;

  pozisyonlar = [
    { value: Pozisyon.Yazilim, label: 'Yazılım Geliştirici' },
    { value: Pozisyon.Tasarim, label: 'Tasarımcı' },
    { value: Pozisyon.Pazarlama, label: 'Pazarlama Uzmanı' },
    { value: Pozisyon.Veri, label: 'Veri Analisti' },
    { value: Pozisyon.Proje, label: 'Proje Yöneticisi' }
  ];

  departmanlar = [
    { value: StajDepartman.Yazilim, label: 'Yazılım Geliştirme' },
    { value: StajDepartman.Tasarim, label: 'UI/UX Tasarım' },
    { value: StajDepartman.Pazarlama, label: 'Dijital Pazarlama' },
    { value: StajDepartman.Veri, label: 'Veri Analizi' },
    { value: StajDepartman.Proje, label: 'Proje Yönetimi' }
  ];
  stajTipleri = [
    { value: StajTipi.Zorunlu, label: 'Zorunlu Staj' },
    { value: StajTipi.Gonullu, label: 'Gönüllü Staj' }
  ];

  ngOnInit() {
    const saved = localStorage.getItem('stajForm');
    if (saved) {
      this.formData = JSON.parse(saved);
    }
    const savedIs = localStorage.getItem('isFormData');
    if (savedIs) {
      this.isFormData = JSON.parse(savedIs);
    }
  }

  ngAfterViewChecked() {
    if (this.selectedForm === 'staj' && this.currentStep === 4) {
      const stajDiv = document.getElementById('recaptcha-staj');
      if ((window as any).grecaptcha && stajDiv) {
        if (!(window as any).grecaptcha.renderedStaj) {
          (window as any).grecaptcha.render(stajDiv);
          (window as any).grecaptcha.renderedStaj = true;
        }
      }
    }
    if (this.selectedForm === 'is' && this.currentStep === 4) {
      const isDiv = document.getElementById('recaptcha-is');
      if ((window as any).grecaptcha && isDiv) {
        if (!(window as any).grecaptcha.renderedIs) {
          (window as any).grecaptcha.render(isDiv);
          (window as any).grecaptcha.renderedIs = true;
        }
      }
    }
  }

  onFormChange() {
    localStorage.setItem('stajForm', JSON.stringify(this.formData));
  }

  onIsFormChange() {
    localStorage.setItem('isFormData', JSON.stringify(this.isFormData));
  }

  onFileChange(event: any, field: string) {
    const file = event.target.files[0];
    if (!file) return;
    if (field === 'cv') {
      const allowedTypes = [
        'application/pdf',
        'application/msword',
        'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
      ];
      if (!allowedTypes.includes(file.type)) {
        alert('Sadece PDF veya Word (doc, docx) dosyası yükleyebilirsiniz.');
        event.target.value = '';
        return;
      }
    }
    if (field === 'digerBelgeler') {
      if (file.type !== 'application/pdf') {
        alert('Sadece PDF dosyası yükleyebilirsiniz.');
        event.target.value = '';
        return;
      }
    }
  }

  removeFile(input: HTMLInputElement) {
    input.value = '';
  }

  selectForm(formType: 'staj' | 'is') {
    this.selectedForm = formType;
  }

  goBack() {
    this.selectedForm = null;
  }

  nextStep() {
    if (this.currentStep < 4) this.currentStep++;
  }

  prevStep() {
    if (this.currentStep > 1) this.currentStep--;
  }

  nextIsStep() {
    if (this.currentIsStep < 5) this.currentIsStep++;
  }

  prevIsStep() {
    if (this.currentIsStep > 1) this.currentIsStep--;
  }

  onIsFormSubmit() {
    localStorage.removeItem('isFormData');
  }

  onSubmit() {
    const response = (window as any).grecaptcha?.getResponse();
    if (!response) {
      alert('Lütfen reCAPTCHA doğrulamasını tamamlayın.');
      return;
    }
    localStorage.removeItem('stajForm');
  }
}
